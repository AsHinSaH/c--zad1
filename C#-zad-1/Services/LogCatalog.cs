using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace C__zad_1
{
    internal static partial class LogCatalog
    {
        public static Catalog Scan(IEnumerable<string> folders, CancellationToken token)
        {
            var catalog = new Catalog();
            var directories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string folder in folders)
            {
                if (token.IsCancellationRequested)
                {
                    return null;
                }
                try
                {
                    var directory = new DirectoryInfo(folder);
                    if (!directories.Add(directory.FullName.TrimEnd(Path.DirectorySeparatorChar)))
                    {
                        continue;
                    }

                    foreach (FileInfo info in directory.EnumerateFiles("*.txt"))
                    {
                        if (token.IsCancellationRequested)
                        {
                            return null;
                        }
                        if (!info.Extension.Equals(".txt", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        try
                        {
                            catalog.Files.Add(LogFile.FromFile(info));
                        }
                        catch (Exception ex) when (IsFileError(ex))
                        {
                            catalog.Errors.Add(info.FullName + " — " + ex.Message);
                        }
                    }
                }
                catch (Exception ex) when (IsFileError(ex) || ex is ArgumentException || ex is NotSupportedException)
                {
                    catalog.Errors.Add(folder + " — " + ex.Message);
                }
            }

            catalog.Files.Sort(Catalog.ByPath);
            return token.IsCancellationRequested ? null : catalog;
        }

        public static CatalogUpdate Rescan(string[] folders,
            Catalog previous, string singleFile, CancellationToken token)
        {
            Catalog next = Scan(folders, token);
            if (next == null)
            {
                return null;
            }

            bool changed = previous.Files.Count != next.Files.Count;
            bool reset = changed;
            for (int i = 0; !reset && i < next.Files.Count; i++)
            {
                LogFile old = previous.Files[i];
                LogFile file = next.Files[i];
                reset = Catalog.ByPath.Compare(old, file) != 0 || InvalidatesResults(old, file);
                changed |= reset || old.Path != file.Path || file.Size != old.Size;
            }

            if (reset && singleFile != null)
            {
                int before = previous.IndexOf(singleFile);
                int after = next.IndexOf(singleFile);
                reset = before < 0 || after < 0 || InvalidatesResults(previous.Files[before], next.Files[after]);
            }
            return new CatalogUpdate { Catalog = next, Changed = changed, ResetResults = reset };
        }

        private static bool InvalidatesResults(LogFile previous, LogFile current)
        {
            return previous.Version.WasReplaced(current.Size, current.Version.ModifiedUtc);
        }

        internal static bool IsFileError(Exception ex)
        {
            return ex is IOException || ex is UnauthorizedAccessException || ex is System.Security.SecurityException;
        }
    }
}

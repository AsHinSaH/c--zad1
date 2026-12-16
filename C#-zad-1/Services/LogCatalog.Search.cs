using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace C__zad_1
{
    internal static partial class LogCatalog
    {
        public static (CatalogUpdate Scan, SearchPage Page) FirstPage(string[] folders, Catalog previous,
            SearchQuery query, CancellationToken token)
        {
            if (query.SingleFilePath != null)
            {
                var file = LogFile.FromFile(new FileInfo(query.SingleFilePath));
                return (null, Search(new[] { file }, new SearchPosition(), query, token));
            }

            CatalogUpdate scan = Rescan(folders, previous, null, token);
            token.ThrowIfCancellationRequested();
            return (scan, Search(scan.Catalog.Files, new SearchPosition(), query, token));
        }

        private static void CaptureVersions(SearchPage page, CancellationToken token)
        {
            foreach (LogFile file in page.Files)
            {
                token.ThrowIfCancellationRequested();
                if (file.Version.HasHash || file.SkippedInSearch)
                {
                    continue;
                }
                try
                {
                    file.CaptureVersion(token);
                }
                catch (Exception ex) when (IsFileError(ex))
                {
                    file.SkippedInSearch = true;
                    page.Errors.Add(file.Path + " — " + ex.Message);
                }
            }
        }

        public static SearchPage Search(IReadOnlyList<LogFile> files, SearchPosition start,
            SearchQuery query, CancellationToken token)
        {
            var page = new SearchPage(files, query, start);
            if (!start.Source.Version.HasHash)
            {
                CaptureVersions(page, token);
            }

            for (int i = start.FileIndex; i < files.Count && !token.IsCancellationRequested; i++)
            {
                LogFile file = files[i];
                if (file.SkippedInSearch)
                {
                    continue;
                }
                SearchPosition resume = i == start.FileIndex ? start : null;
                using (var reader = new LogReader(file.Path, token, file.Version))
                {
                    foreach (SearchHit hit in reader.FindHits(file, query, page.Errors, resume))
                    {
                        if (!page.TryAdd(hit, i))
                        {
                            return page;
                        }
                    }
                }
            }
            return token.IsCancellationRequested ? null : page;
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace C__zad_1
{
    internal static partial class LogCatalog
    {
        public static ExportReport ExportToText(string path, bool overwrite, IReadOnlyList<LogFile> files,
            SearchQuery query, CancellationToken token)
        {
            string destination = Path.GetFullPath(path);
            if (files.Any(file => StringComparer.OrdinalIgnoreCase.Equals(file.Path, destination)))
            {
                throw new IOException("Wybierz inną nazwę pliku. Wyniki nie mogą zastąpić przeszukiwanego logu.");
            }

            var report = new ExportReport();
            FileStorage.Save(destination, overwrite, temporaryPath =>
            {
                using (var writer = new StreamWriter(temporaryPath, false, new UTF8Encoding(true)))
                {
                    writer.WriteLine("Plik\tWiersz\tKolumna\tTreść");
                    foreach (LogFile file in files)
                    {
                        token.ThrowIfCancellationRequested();
                        if (file.SkippedInSearch)
                        {
                            report.Errors.Add(file.Path + " — Plik był niedostępny przy rozpoczęciu wyszukiwania.");
                            continue;
                        }
                        ExportFile(writer, file, query, report, token);
                    }
                }

                token.ThrowIfCancellationRequested();
                ValidateExport(report, overwrite);
            }, token);
            return report;
        }

        private static void ValidateExport(ExportReport report, bool overwrite)
        {
            if (!overwrite && report.Count > 0)
            {
                return;
            }
            if (report.Errors.Count > 0)
            {
                throw new IOException("Nie odczytano wszystkich logów. Eksport przerwany." +
                    Environment.NewLine + string.Join(Environment.NewLine, report.Errors));
            }
            if (overwrite && report.Count == 0)
            {
                throw new IOException("Brak aktualnych trafień. Zachowano poprzedni plik.");
            }
        }

        internal static void ExportFile(TextWriter writer, LogFile file, SearchQuery query,
            ExportReport report, CancellationToken token)
        {
            SearchHit pendingRow = null;
            try
            {
                // Przed eksportem wymuszamy pełną weryfikację zawartości pliku.
                using (var reader = new LogReader(file.Path, token, file.Version, verifyContent: true))
                {
                    long previousLine = 0;
                    string fullText = null;
                    foreach (SearchHit hit in reader.FindHits(file, query, report.Errors))
                    {
                        pendingRow = hit;
                        if (hit.Line != previousLine)
                        {
                            fullText = hit.LineRange.ByteCount <= LineFragment.Size
                                ? hit.Text
                                : reader.ReadBoundedLine(hit.LineRange)?.Replace('\0', '␀');
                            previousLine = hit.Line;
                        }
                        WriteRow(writer, reader, hit, fullText);
                        pendingRow = null;
                        report.Count++;
                    }
                }
            }
            catch (Exception ex) when (IsFileError(ex))
            {
                if (pendingRow != null)
                {
                    throw new IOException(
                        $"Nie udało się zapisać wiersza {pendingRow.Line} z pliku {file.Path}. {ex.Message}", ex);
                }
                report.Errors.Add(file.Path + " — " + ex.Message);
            }
        }

        private static void WriteRow(TextWriter writer, LogReader reader, SearchHit hit, string fullText)
        {
            writer.Write($"{hit.File}\t{hit.Line}\t{hit.Column}\t");
            if (fullText != null)
            {
                writer.WriteLine(fullText);
                return;
            }
            reader.WriteLine(writer, hit.LineRange);
        }
    }
}

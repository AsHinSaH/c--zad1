using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace C__zad_1
{
    internal sealed class SearchQuery
    {
        public string Phrase { get; }
        public StringComparison Comparison { get; }
        public string SingleFilePath { get; }
        public bool EveryOccurrence { get; }
        public Regex Pattern { get; }

        public SearchQuery(string phrase, bool matchCase, bool everyOccurrence, bool useRegex = false,
            string singleFilePath = null)
        {
            if (string.IsNullOrEmpty(phrase))
            {
                throw new ArgumentException("Wpisz tekst do wyszukania.");
            }
            if (useRegex)
            {
                RegexOptions options = RegexOptions.CultureInvariant;
                if (!matchCase)
                {
                    options |= RegexOptions.IgnoreCase;
                }
                Pattern = new Regex(phrase, options, TimeSpan.FromMilliseconds(500));
            }
            Phrase = phrase;
            SingleFilePath = singleFilePath;
            Comparison = matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            EveryOccurrence = everyOccurrence;
        }
    }

    internal struct SearchLine
    {
        public LogLine Range;
        public long WindowBytes;
        public long WindowColumn;
        public FileVersion Version;
    }

    internal sealed class SearchPosition
    {
        public int FileIndex;
        public SearchLine Source;
        public long Line = 1;
        public long Column;
    }

    internal sealed class SearchHit
    {
        public SearchHit(SearchLine source, long column, string text, string matchText)
        {
            Source = source;
            Column = column + 1;
            Text = text.Replace('\0', '␀');
            MatchText = matchText;
        }

        [DisplayName("Plik")]
        public string File { get; set; }
        [DisplayName("Wiersz")]
        public long Line { get; set; }
        [DisplayName("Kolumna")]
        public long Column { get; set; }
        [DisplayName("Treść")]
        public string Text { get; set; }
        internal SearchLine Source;
        internal string MatchText;
        internal LogLine LineRange => Source.Range;
    }

    internal sealed class SearchPage
    {
        private const int PageSize = 500;
        public IReadOnlyList<LogFile> Files { get; }
        public SearchQuery Query { get; }
        public SearchPosition Start { get; }
        public List<SearchHit> Hits { get; } = new List<SearchHit>();
        public List<string> Errors { get; } = new List<string>();
        public SearchPosition Next { get; private set; }

        public SearchPage(IReadOnlyList<LogFile> files, SearchQuery query, SearchPosition start)
        {
            Files = files;
            Query = query;
            Start = start;
        }

        public bool TryAdd(SearchHit hit, int fileIndex)
        {
            if (Hits.Count < PageSize)
            {
                Hits.Add(hit);
                return true;
            }

            Next = new SearchPosition
            {
                FileIndex = fileIndex,
                Source = hit.Source,
                Line = hit.Line,
                Column = hit.Column - 1
            };
            return false;
        }
    }

    internal sealed class ExportReport
    {
        public long Count;
        public HashSet<string> Errors { get; } = new HashSet<string>();
    }
}

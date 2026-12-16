using System;
using System.Collections.Generic;

namespace C__zad_1
{
    internal sealed partial class LogReader
    {
        private const int ContextBefore = 80;
        private const int PreviewSize = 560;

        public IEnumerable<SearchHit> FindHits(LogFile file, SearchQuery query,
            ICollection<string> errors, SearchPosition resume = null)
        {
            long number = resume?.Line ?? 1;
            long column = resume?.Column ?? 0;
            bool reportedLongLine = false;
            SearchLine source = resume?.Source ?? default;
            long offset = Math.Max(Start, source.Range.Start);
            bool reuseLine = source.Range.Next > 0 && source.Version.IsCurrent(file.Size, file.Version.ModifiedUtc);

            while (offset < Length && !token.IsCancellationRequested)
            {
                if (!reuseLine)
                {
                    if (!TryReadLine(offset, out LogLine line))
                    {
                        yield break;
                    }
                    source = new SearchLine { Range = line, Version = file.Version };
                }

                IEnumerable<SearchHit> matches;
                if (query.Pattern == null)
                {
                    matches = source.Range.ByteCount <= LineFragment.Size
                        ? FindInLine(source, query, (int)column)
                        : FindInChunks(source, query, column);
                }
                else
                {
                    string text = ReadBoundedLine(source.Range);
                    if (text == null && !reportedLongLine)
                    {
                        errors.Add($"{file.Path} — Regex pomija wiersze dłuższe niż {RegexLineLimit:N0} znaków UTF-16. Pierwszy pominięty wiersz: {number:N0}.");
                        reportedLongLine = true;
                    }
                    matches = FindRegex(source, query.Pattern, text, column);
                }

                foreach (SearchHit hit in matches)
                {
                    hit.File = file.Path;
                    hit.Line = number;
                    yield return hit;
                    if (!query.EveryOccurrence)
                    {
                        break;
                    }
                }
                offset = source.Range.Next;
                number++;
                column = 0;
                reuseLine = false;
            }
        }

        private static int ContextSize(int matchLength)
        {
            return Math.Max(PreviewSize, matchLength + 2 * ContextBefore);
        }

        private IEnumerable<SearchHit> FindInLine(SearchLine source, SearchQuery query, int column)
        {
            string text = ReadBoundedLine(source.Range);
            while (column < text.Length && !token.IsCancellationRequested)
            {
                int index = text.IndexOf(query.Phrase, column, query.Comparison);
                if (index < 0)
                {
                    yield break;
                }
                yield return new SearchHit(source, index, text, query.Phrase);
                column = index + 1;
            }
        }

        private IEnumerable<SearchHit> FindInChunks(SearchLine source, SearchQuery query, long column)
        {
            LogLine line = source.Range;
            line.Start += source.WindowBytes;
            long start = source.WindowColumn;
            string window = "";
            string phrase = query.Phrase;
            int context = ContextSize(phrase.Length);

            foreach (var part in ReadText(line))
            {
                window += part.Text;
                bool shortLine = start == 0 && window.Length <= LineFragment.Size;
                if (shortLine && !part.Last)
                {
                    continue;
                }
                int lastIndex = window.Length - (part.Last ? phrase.Length : context);
                long from = column - start;
                while (from <= lastIndex && !token.IsCancellationRequested)
                {
                    int index = window.IndexOf(phrase, (int)from, query.Comparison);
                    if (index < 0 || index > lastIndex)
                    {
                        break;
                    }

                    string text = shortLine ? window : MatchContext(window, index, start, context, part.Last);
                    yield return new SearchHit(source, start + index, text, phrase);
                    from = index + 1;
                }

                if (!part.Last)
                {
                    column = Math.Max(column, start + lastIndex + 1);
                    string tail = KeepContext(window, start, lastIndex, ref source);
                    start += window.Length - tail.Length;
                    window = tail;
                }
            }
        }

        private string KeepContext(string window, long start, int lastIndex, ref SearchLine source)
        {
            // Zachowujemy końcówkę bufora, aby wykryć frazę na granicy dwóch porcji.
            int cut = lastIndex - ContextBefore;
            if (cut <= 0)
            {
                return window;
            }
            if (char.IsHighSurrogate(window[cut - 1]))
            {
                cut--;
            }

            string tail = window.Substring(cut);
            if (source.WindowColumn == start && window.IndexOf('\uFFFD', 0, cut) < 0)
            {
                source.WindowBytes += encoding.GetByteCount(window) - encoding.GetByteCount(tail);
                source.WindowColumn += cut;
            }
            return tail;
        }

        public string ReadBoundedLine(LogLine line)
        {
            if (line.Start >= bufferStart && line.End <= bufferStart + bufferLength)
            {
                return encoding.GetString(buffer, (int)(line.Start - bufferStart), (int)line.ByteCount);
            }
            string text = ReadSlice(line, 0, RegexLineLimit, out bool clipped);
            return clipped ? null : text;
        }

        private static string MatchContext(string window, int index, long start, int maximum, bool last)
        {
            int from = Math.Max(0, index - ContextBefore);
            if (from > 0 && char.IsLowSurrogate(window[from]))
            {
                from--;
            }
            bool prefix = start + from > 0;
            int end = Math.Min(window.Length, from + maximum - (prefix ? 1 : 0));
            if (end < window.Length && char.IsHighSurrogate(window[end - 1]))
            {
                end--;
            }
            return (prefix ? "…" : "") + window.Substring(from, end - from)
                + (last && end == window.Length ? "" : "…");
        }
    }
}

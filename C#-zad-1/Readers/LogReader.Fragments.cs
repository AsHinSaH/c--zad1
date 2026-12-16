using System;
using System.IO;
using System.Text;
using System.Threading;

namespace C__zad_1
{
    internal sealed partial class LogReader
    {
        public static LineFragment LoadResultFragment(SearchHit hit, FragmentPosition position,
            StringComparison comparison, CancellationToken token)
        {
            using (var reader = new LogReader(hit.File, token))
            {
                DateTime modified = File.GetLastWriteTimeUtc(hit.File);
                if (hit.Source.Version.WasReplaced(reader.stream, modified, token))
                {
                    return null;
                }
                if (reader.Length > hit.Source.Version.Length && hit.MatchText.Length > 0)
                {
                    LogLine range = hit.LineRange;
                    range.Start += hit.Source.WindowBytes;
                    long skip = hit.Column - 1 - hit.Source.WindowColumn;
                    string actual = reader.ReadSlice(range, skip, hit.MatchText.Length, out _).Replace('\0', '␀');
                    if (!string.Equals(actual, hit.MatchText, comparison))
                    {
                        return null;
                    }
                }
                return reader.ReadFragment(hit.LineRange, position);
            }
        }

        public static LineFragment LoadFragment(string path, LogPage page, int index,
            FragmentPosition position, CancellationToken token)
        {
            if (token.IsCancellationRequested)
            {
                return null;
            }
            using (var reader = new LogReader(path, token))
            {
                if (page.Version.WasReplaced(reader.stream, File.GetLastWriteTimeUtc(path), token))
                {
                    throw new IOException("Plik zmienił się. Otwórz go ponownie z listy.");
                }
                return reader.ReadFragment(page.Lines[index], position);
            }
        }

        private LineFragment ReadFragment(LogLine line, FragmentPosition position)
        {
            line.Start += position.ByteOffset;
            if (line.End > Length || line.Start > line.End)
            {
                throw new IOException("Plik zmienił się. Otwórz go ponownie.");
            }

            string text = ReadSlice(line, position.Skip, LineFragment.Size, out bool hasNext);
            if (token.IsCancellationRequested)
            {
                return null;
            }
            return new LineFragment
            {
                Position = position,
                Text = text.Replace('\0', '␀'),
                Next = hasNext ? position.Next(text, encoding) : null
            };
        }

        private string ReadSlice(LogLine line, long skip, int maximum, out bool hasNext)
        {
            var text = new StringBuilder();
            foreach (var part in ReadText(line))
            {
                if (skip >= part.Text.Length)
                {
                    skip -= part.Text.Length;
                    continue;
                }
                int start = (int)skip;
                skip = 0;
                text.Append(part.Text, start, Math.Min(part.Text.Length - start, maximum + 1 - text.Length));
                if (text.Length > maximum)
                {
                    break;
                }
            }

            hasNext = text.Length > maximum;
            if (hasNext)
            {
                text.Length = char.IsHighSurrogate(text[maximum - 1]) ? maximum - 1 : maximum;
            }
            return text.ToString();
        }
    }
}

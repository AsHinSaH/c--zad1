using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace C__zad_1
{
    internal sealed partial class LogReader
    {
        public static LogPage LoadPage(string path, CancellationToken token,
            LogPage previous = null, SearchHit hit = null, int direction = 0)
        {
            if (token.IsCancellationRequested)
            {
                return null;
            }

            using (var reader = new LogReader(path, token))
            {
                DateTime modified = File.GetLastWriteTimeUtc(path);
                if (hit != null && hit != previous?.Hit)
                {
                    if (hit.Source.Version.WasReplaced(reader.stream, modified, token))
                    {
                        return null;
                    }
                    if (previous?.Hit == null || !previous.Hit.Source.Version.SameContent(hit.Source.Version)
                        || !hit.Source.Version.IsCurrent(reader.Length, modified))
                    {
                        previous = null;
                    }
                }
                else if (previous != null && previous.Version.WasReplaced(reader.stream, modified, token))
                {
                    return reader.ReadPage(reader.Start, 1, null, modified, reset: true);
                }
                if (direction == 0 && previous != null && previous.Version.IsCurrent(reader.Length, modified))
                {
                    LogPage cached = previous.SelectHit(hit);
                    if (cached != null)
                    {
                        return cached;
                    }
                }
                return reader.ReadRequestedPage(previous, hit, direction, modified);
            }
        }

        private LogPage ReadRequestedPage(LogPage previous, SearchHit hit, int direction, DateTime modified)
        {
            if (hit != null)
            {
                return ReadPage(hit.LineRange.Start, hit.Line, hit, modified);
            }
            if (previous == null)
            {
                return ReadPage(Start, 1, null, modified);
            }
            if (direction > 0)
            {
                return ReadPage(previous.NextOffset, previous.LastLine + 1, null, modified);
            }
            if (direction < 0)
            {
                long offset = PreviousPageOffset(previous.Offset, previous.FirstLine);
                long firstLine = Math.Max(1, previous.FirstLine - LogPage.LineCount);
                return ReadPage(offset, firstLine, null, modified);
            }
            return ReadPage(previous.Offset, previous.FirstLine, null, modified);
        }

        private long PreviousPageOffset(long offset, long firstLine)
        {
            CheckPageOffset(offset, firstLine);
            if (firstLine <= LogPage.LineCount + 1)
            {
                return Start;
            }
            for (int i = 0; i < LogPage.LineCount; i++)
            {
                token.ThrowIfCancellationRequested();
                offset = PreviousLine(offset);
            }
            return offset;
        }

        private void CheckPageOffset(long offset, long firstLine)
        {
            if (offset >= Length && firstLine > 1)
            {
                throw new IOException("Plik zmienił się. Otwórz go ponownie lub ponów wyszukiwanie.");
            }
        }

        private LogPage ReadPage(long offset, long firstLine, SearchHit hit, DateTime modified, bool reset = false)
        {
            offset = Math.Max(offset, Start);
            CheckPageOffset(offset, firstLine);
            var lines = new List<LogLine>(LogPage.LineCount);
            var page = new LogPage(lines)
            {
                Offset = offset,
                FileReplaced = reset,
                FirstLine = firstLine,
                Hit = hit
            };
            var text = new StringBuilder();
            bool reuseHit = hit != null && hit.LineRange.Start == offset &&
                hit.Source.Version.IsCurrent(Length, modified);

            for (int i = 0; i < LogPage.LineCount && offset < Length; i++)
            {
                LogLine line;
                if (i == 0 && reuseHit)
                {
                    line = hit.LineRange;
                }
                else if (!TryReadLine(offset, out line))
                {
                    return null;
                }

                lines.Add(line);
                if (i > 0)
                {
                    text.Append('\n');
                }
                text.Append(firstLine + i).Append("  |  ");
                LogPreview preview = i == 0 && hit != null
                    ? PreviewHit(line, page, text.Length, reuseHit)
                    : Preview(line, 0, 0, PreviewSize);
                text.Append(preview.Text.Replace('\0', '␀'));
                offset = line.Next;
            }
            page.Version = reuseHit
                ? hit.Source.Version
                : new FileVersion(Length, modified, stream, offset, token);
            page.Text = text.ToString();
            return token.IsCancellationRequested ? null : page;
        }

        private LogPreview PreviewHit(LogLine line, LogPage page, int prefixLength, bool reuseHit)
        {
            SearchHit hit = page.Hit;
            long baseColumn = 0;
            if (reuseHit)
            {
                line.Start += hit.Source.WindowBytes;
                baseColumn = hit.Source.WindowColumn;
            }
            int length = hit.MatchText.Length;
            LogPreview preview = Preview(line, baseColumn, hit.Column - 1, ContextSize(length));
            page.FirstColumn = preview.FirstColumn;
            page.ContentLength = preview.ContentLength;
            page.Selection = prefixLength + preview.Selection;
            page.SelectionLength = Math.Min(length, preview.Text.Length - preview.Selection);
            return preview;
        }

        private LogPreview Preview(LogLine line, long baseColumn, long column, int maximum)
        {
            long start = Math.Max(0, column - ContextBefore);
            string text = ReadSlice(line, start - baseColumn, maximum, out bool clipped);
            if (text.Length > 0 && char.IsLowSurrogate(text[0]))
            {
                text = text.Substring(1);
                start++;
            }
            int selection = (int)Math.Min(text.Length, column - start);
            return new LogPreview
            {
                Text = (start > 0 ? "…" : "") + text + (clipped ? "…" : ""),
                Selection = selection + (start > 0 ? 1 : 0),
                FirstColumn = start,
                ContentLength = text.Length
            };
        }
    }
}

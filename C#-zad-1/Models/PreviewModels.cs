using System;
using System.Collections.Generic;
using System.Text;

namespace C__zad_1
{
    internal struct LogLine
    {
        public long Start;
        public long End;
        public long Next;
        public long ByteCount => End - Start;
    }

    internal sealed class LogPreview
    {
        public string Text;
        public int Selection;
        public long FirstColumn;
        public int ContentLength;
    }

    internal sealed class LogPage
    {
        public const int LineCount = 100;
        public IReadOnlyList<LogLine> Lines { get; }
        public string Text;
        public long Offset;
        public FileVersion Version;
        public bool FileReplaced;
        public long FirstLine;
        public long LastLine => FirstLine + Lines.Count - 1;
        public long NextOffset => Lines.Count == 0 ? Offset : Lines[Lines.Count - 1].Next;
        public bool HasNext => NextOffset < Version.Length;
        public int Selection;
        public int SelectionLength;
        public SearchHit Hit;
        public long FirstColumn;
        public int ContentLength;

        public LogPage(IReadOnlyList<LogLine> lines)
        {
            Lines = lines;
        }

        public bool HasSameSelection(LogPage previous)
        {
            return SelectionLength == previous.SelectionLength &&
                string.CompareOrdinal(Text, Selection, previous.Text, previous.Selection, SelectionLength) == 0;
        }

        public LogPage WithoutHit()
        {
            return new LogPage(Lines)
            {
                Text = Text,
                Offset = Offset,
                Version = Version,
                FirstLine = FirstLine,
                FirstColumn = FirstColumn,
                ContentLength = ContentLength,
                Selection = Selection
            };
        }

        public LogPage SelectHit(SearchHit hit)
        {
            if (hit == Hit)
            {
                return this;
            }
            if (hit == null || Hit == null)
            {
                return null;
            }
            if (hit.Line != FirstLine || hit.LineRange.Start != Offset)
            {
                return null;
            }
            int length = hit.MatchText.Length;
            long column = hit.Column - 1;
            if (column < FirstColumn || column + length > FirstColumn + ContentLength)
            {
                return null;
            }

            var page = WithoutHit();
            page.Selection += (int)(hit.Column - Hit.Column);
            page.SelectionLength = length;
            page.Hit = hit;
            return page;
        }
    }

    internal sealed class LineFragment
    {
        public const int Size = 8192;
        public string Text;
        public FragmentPosition Position;
        public FragmentPosition Next;

        public string Describe(long line)
        {
            return Text.Length == 0 ? $"Wiersz {line:N0} jest pusty"
                : $"Wiersz {line:N0}   |   Kolumny {Position.Column + 1:N0}–{Position.Column + Text.Length:N0}";
        }
    }

    internal sealed class FragmentPosition
    {
        public long Column;
        public long ByteOffset;
        public long Skip;
        public FragmentPosition Previous;

        public FragmentPosition Next(string text, Encoding encoding)
        {
            var next = new FragmentPosition
            {
                Previous = this,
                Column = Column + text.Length,
                ByteOffset = ByteOffset
            };

            // Po błędzie dekodowania liczba bajtów może być nieznana.
            if (Skip > 0 || text.Contains("\uFFFD"))
            {
                next.Skip = Skip + text.Length;
            }
            else
            {
                next.ByteOffset += encoding.GetByteCount(text);
            }
            return next;
        }
    }
}

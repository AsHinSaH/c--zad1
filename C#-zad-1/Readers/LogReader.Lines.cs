using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace C__zad_1
{
    internal sealed partial class LogReader
    {
        public bool TryReadLine(long start, out LogLine line)
        {
            line = default(LogLine);
            long offset = start;
            while (offset < Length && !token.IsCancellationRequested)
            {
                int index = Fill(offset);
                if (index < 0)
                {
                    return false;
                }
                int limit = bufferLength - width + 1;
                if (index >= limit)
                {
                    break;
                }
                while (index < limit)
                {
                    int value = LineBreakAt(index);
                    if (value != 0)
                    {
                        long end = bufferStart + index;
                        long next = end + width;
                        if (value == '\r' && next < Length && ReadLineBreak(next) == '\n')
                        {
                            next += width;
                        }
                        line = new LogLine { Start = start, End = end, Next = next };
                        return !token.IsCancellationRequested;
                    }
                    index += width;
                }
                offset = bufferStart + index;
            }
            line = new LogLine { Start = start, End = Length, Next = Length };
            return !token.IsCancellationRequested;
        }

        private long PreviousLine(long offset)
        {
            long position = offset - width;
            if (position < Start)
            {
                return Start;
            }
            if (ReadLineBreak(position) == '\n' && position - width >= Start && ReadLineBreak(position - width) == '\r')
            {
                position -= width;
            }
            for (position -= width; position >= Start && !token.IsCancellationRequested; position -= width)
            {
                if (ReadLineBreak(position) != 0)
                {
                    return position + width;
                }
            }
            return Start;
        }

        public void WriteLine(TextWriter writer, LogLine line)
        {
            foreach (var part in ReadText(line))
            {
                writer.Write(part.Text.Replace('\0', '␀'));
            }
            writer.WriteLine();
        }

        private IEnumerable<(string Text, bool Last)> ReadText(LogLine line)
        {
            const int chunkSize = 16384;
            long byteCount = line.ByteCount;
            if (byteCount == 0 || token.IsCancellationRequested)
            {
                yield break;
            }
            int index = Fill(line.Start);
            if (index < 0)
            {
                yield break;
            }
            if (byteCount <= Math.Min(bufferLength - index, chunkSize))
            {
                yield return (encoding.GetString(buffer, index, (int)byteCount), true);
                yield break;
            }
            if (characters == null)
            {
                characters = new char[encoding.GetMaxCharCount(chunkSize)];
            }
            Decoder decoder = encoding.GetDecoder();
            long offset = line.Start;
            while (offset < line.End && !token.IsCancellationRequested)
            {
                int count = (int)Math.Min(Math.Min(bufferLength - index, chunkSize), line.End - offset);
                offset += count;
                int length = decoder.GetChars(buffer, index, count, characters, 0, offset == line.End);
                if (length > 0)
                {
                    yield return (new string(characters, 0, length), offset == line.End);
                }
                if (offset < line.End)
                {
                    index = Fill(offset);
                    if (index < 0)
                    {
                        yield break;
                    }
                }
            }
        }
    }
}

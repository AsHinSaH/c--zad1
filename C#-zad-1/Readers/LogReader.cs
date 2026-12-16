using System;
using System.IO;
using System.Text;
using System.Threading;

namespace C__zad_1
{
    internal sealed class LogChangedException : IOException
    {
        public LogChangedException() : base("Plik zmienił się. Ponów wyszukiwanie.") { }
    }

    internal sealed partial class LogReader : IDisposable
    {
        private readonly FileStream stream;
        private readonly CancellationToken token;
        private readonly byte[] buffer = new byte[65536];
        private char[] characters;
        private readonly Encoding encoding;
        private readonly int width;
        private readonly bool bigEndian;
        private long bufferStart = -1;
        private int bufferLength;
        public long Start { get; }
        public long Length { get; }
        public LogReader(string path, CancellationToken token, FileVersion? version = null,
            bool verifyContent = false)
        {
            this.token = token;
            stream = new FileStream(path, FileMode.Open, FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete);
            try
            {
                if (version.HasValue && version.Value.WasReplaced(stream, File.GetLastWriteTimeUtc(path),
                    token, verifyContent))
                {
                    throw new LogChangedException();
                }
                Length = version?.Length ?? stream.Length;
                Fill(0);
                encoding = Encoding.UTF8;
                width = 1;
                if (bufferLength >= 4 && buffer[0] == 0xff && buffer[1] == 0xfe && buffer[2] == 0 && buffer[3] == 0)
                {
                    encoding = Encoding.UTF32;
                    width = 4;
                    Start = 4;
                }
                else if (bufferLength >= 4 && buffer[0] == 0 && buffer[1] == 0 && buffer[2] == 0xfe && buffer[3] == 0xff)
                {
                    encoding = new UTF32Encoding(true, true);
                    width = 4;
                    bigEndian = true;
                    Start = 4;
                }
                else if (bufferLength >= 2 && buffer[0] == 0xff && buffer[1] == 0xfe)
                {
                    encoding = Encoding.Unicode;
                    width = 2;
                    Start = 2;
                }
                else if (bufferLength >= 2 && buffer[0] == 0xfe && buffer[1] == 0xff)
                {
                    encoding = Encoding.BigEndianUnicode;
                    width = 2;
                    bigEndian = true;
                    Start = 2;
                }
                else if (bufferLength >= 3 && buffer[0] == 0xef && buffer[1] == 0xbb && buffer[2] == 0xbf)
                {
                    Start = 3;
                }
            }
            catch
            {
                stream.Dispose();
                throw;
            }
        }

        private int Fill(long offset)
        {
            if (offset < bufferStart || offset >= bufferStart + bufferLength)
            {
                if (token.IsCancellationRequested)
                {
                    return -1;
                }
                bufferStart = offset - offset % buffer.Length;
                stream.Position = bufferStart;
                bufferLength = 0;
                int requested = (int)Math.Min(buffer.Length, Length - bufferStart);
                while (bufferLength < requested)
                {
                    int read = stream.Read(buffer, bufferLength, requested - bufferLength);
                    if (read == 0)
                    {
                        throw new IOException("Plik został skrócony podczas odczytu.");
                    }
                    bufferLength += read;
                }
            }
            return (int)(offset - bufferStart);
        }

        private int ReadLineBreak(long offset)
        {
            int index = Fill(offset);
            return index >= 0 && index + width <= bufferLength ? LineBreakAt(index) : 0;
        }

        private int LineBreakAt(int index)
        {
            int valueIndex = bigEndian ? index + width - 1 : index;
            byte value = buffer[valueIndex];
            if (value != '\r' && value != '\n')
            {
                return 0;
            }
            // W UTF-16 i UTF-32 sprawdzamy wszystkie bajty znaku końca wiersza.
            for (int i = index; i < index + width; i++)
            {
                if (i != valueIndex && buffer[i] != 0)
                {
                    return 0;
                }
            }
            return value;
        }

        public void Dispose()
        {
            stream.Dispose();
        }
    }
}

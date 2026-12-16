using System;
using System.IO;
using System.Threading;

namespace C__zad_1
{
    internal static class FileStorage
    {
        public static void Save(string destination, bool overwrite, Action<string> write,
            CancellationToken token = default(CancellationToken))
        {
            string temporary = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                token.ThrowIfCancellationRequested();
                write(temporary);
                token.ThrowIfCancellationRequested();
                if (overwrite && File.Exists(destination))
                {
                    File.Replace(temporary, destination, null);
                }
                else
                {
                    File.Move(temporary, destination);
                }
            }
            finally
            {
                File.Delete(temporary);
            }
        }
    }
}

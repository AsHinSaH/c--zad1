using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace C__zad_1
{
    internal static class FileChangeTime
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct FileBasicInfo
        {
            public long CreationTime;
            public long LastAccessTime;
            public long LastWriteTime;
            public long ChangeTime;
            public uint Attributes;
        }

        [DllImport("kernel32.dll")]
        private static extern bool GetFileInformationByHandleEx(SafeFileHandle handle,
            int infoClass, out FileBasicInfo info, int size);

        public static long Read(FileStream stream)
        {
            const int basicInfo = 0;
            return GetFileInformationByHandleEx(stream.SafeFileHandle, basicInfo,
                out FileBasicInfo info, Marshal.SizeOf<FileBasicInfo>()) ? info.ChangeTime : 0;
        }
    }

    internal readonly struct FileVersion
    {
        public readonly long Length;
        public readonly DateTime ModifiedUtc;
        private readonly byte[] contentHash;
        private readonly long checkedLength;
        private readonly long changeTime;
        public bool HasHash => contentHash != null;

        public FileVersion(long length, DateTime modifiedUtc)
        {
            Length = length;
            ModifiedUtc = modifiedUtc;
            checkedLength = 0;
            changeTime = 0;
            contentHash = null;
        }

        public FileVersion(long length, DateTime modifiedUtc, FileStream stream, long bytesToCheck,
            CancellationToken token) : this(length, modifiedUtc)
        {
            checkedLength = bytesToCheck;
            changeTime = FileChangeTime.Read(stream);
            contentHash = ComputeHash(stream, checkedLength, token);
        }

        public bool SameContent(FileVersion other)
        {
            return HasHash && other.HasHash && checkedLength == other.checkedLength
                && contentHash.SequenceEqual(other.contentHash);
        }

        public bool WasReplaced(FileStream stream, DateTime modifiedUtc, CancellationToken token,
            bool verifyContent = false)
        {
            token.ThrowIfCancellationRequested();
            long length = stream.Length;
            if (WasReplaced(length, modifiedUtc))
            {
                return true;
            }
            // Pomijamy ponowne liczenie skrótu, jeśli plik się nie zmienił.
            if (!verifyContent && length == Length && changeTime != 0 && changeTime == FileChangeTime.Read(stream))
            {
                return false;
            }
            return HasHash && !contentHash.SequenceEqual(ComputeHash(stream, checkedLength, token));
        }

        private static byte[] ComputeHash(Stream stream, long length, CancellationToken token)
        {
            // Granica pozostaje stała, nawet gdy inny program dopisuje dane.
            byte[] buffer = new byte[65536];
            stream.Position = 0;
            using (var hash = new SHA256Cng())
            {
                while (length > 0)
                {
                    token.ThrowIfCancellationRequested();
                    int count = stream.Read(buffer, 0, (int)Math.Min(length, buffer.Length));
                    if (count == 0)
                    {
                        throw new LogChangedException();
                    }
                    hash.TransformBlock(buffer, 0, count, null, 0);
                    length -= count;
                }
                hash.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
                return hash.Hash;
            }
        }

        public bool WasReplaced(long length, DateTime modifiedUtc)
        {
            return length < Length || (length == Length && modifiedUtc != ModifiedUtc);
        }

        public bool IsCurrent(long length, DateTime modifiedUtc)
        {
            return length == Length && modifiedUtc == ModifiedUtc;
        }
    }

    internal sealed class LogFile
    {
        public void CaptureVersion(CancellationToken token)
        {
            using (var stream = File.Open(Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            {
                long length = stream.Length;
                Version = new FileVersion(length, File.GetLastWriteTimeUtc(Path), stream, length, token);
            }
        }

        public static LogFile FromFile(FileInfo info)
        {
            info.Refresh();
            return new LogFile
            {
                Name = info.Name,
                Path = info.FullName,
                Version = new FileVersion(info.Length, info.LastWriteTimeUtc)
            };
        }

        [DisplayName("Nazwa")]
        public string Name { get; set; }
        [DisplayName("Ścieżka")]
        public string Path { get; set; }
        [DisplayName("Rozmiar (B)")]
        public long Size => Version.Length;
        [DisplayName("Zmodyfikowano")]
        public DateTime Modified => Version.ModifiedUtc.ToLocalTime();
        internal FileVersion Version;
        internal bool SkippedInSearch;
    }

    internal sealed class Catalog
    {
        internal static readonly IComparer<LogFile> ByPath = Comparer<LogFile>.Create(
            (left, right) => StringComparer.OrdinalIgnoreCase.Compare(left.Path, right.Path));

        public int IndexOf(string path)
        {
            return path == null ? -1 : Files.BinarySearch(new LogFile { Path = path }, ByPath);
        }

        public List<LogFile> Files { get; } = new List<LogFile>();
        public List<string> Errors { get; } = new List<string>();
    }

    internal sealed class CatalogUpdate
    {
        public Catalog Catalog;
        public bool Changed;
        public bool ResetResults;
    }
}

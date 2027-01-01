#if WEB_RUNTIME
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace MinorShift.Emuera.Runtime.Utils;

public static class WebZipVirtualFs
{
    private readonly record struct ZipEntryRef(ZipArchive Archive, ZipArchiveEntry Entry, long Length);

    public static bool LowMemoryMode;

    private static readonly object SyncLock = new();
    private static readonly List<ZipArchive> Archives = [];
    private static readonly Dictionary<string, ZipEntryRef> Entries = new(StringComparer.OrdinalIgnoreCase);

    public static void Clear()
    {
        lock (SyncLock)
        {
            Entries.Clear();
            foreach (var archive in Archives)
            {
                try { archive.Dispose(); } catch { }
            }
            Archives.Clear();
        }
    }

    public static void RegisterZip(string rootDir, string zipPath, out long uncompressedBytes, out int entryCount)
    {
        string normalizedRoot = Path.GetFullPath(rootDir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var stream = File.OpenRead(zipPath);
        var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: false);
        long totalBytes = 0;
        int count = 0;

        lock (SyncLock)
        {
            Archives.Add(archive);
            foreach (var entry in archive.Entries)
            {
                if (string.IsNullOrEmpty(entry.Name) || entry.FullName.EndsWith('/'))
                    continue;
                string rel = entry.FullName
                    .Replace('/', Path.DirectorySeparatorChar)
                    .Replace('\\', Path.DirectorySeparatorChar)
                    .TrimStart(Path.DirectorySeparatorChar);
                string fullPath = Path.GetFullPath(Path.Combine(normalizedRoot, rel));
                Entries[fullPath] = new ZipEntryRef(archive, entry, entry.Length);
                totalBytes += entry.Length;
                count++;
            }
        }

        uncompressedBytes = totalBytes;
        entryCount = count;
    }

    private static string NormalizePath(string path) =>
        Path.GetFullPath(path.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar));

    public static bool TryReadAllBytes(string path, out byte[] bytes)
    {
        if (string.IsNullOrEmpty(path))
        {
            bytes = [];
            return false;
        }
        string fullPath = NormalizePath(path);
        lock (SyncLock)
        {
            if (!Entries.TryGetValue(fullPath, out var entryRef))
            {
                bytes = [];
                return false;
            }
            using var entryStream = entryRef.Entry.Open();
            if (entryRef.Length > 0 && entryRef.Length <= int.MaxValue)
            {
                byte[] buf = new byte[(int)entryRef.Length];
                entryStream.ReadExactly(buf);
                bytes = buf;
                return true;
            }
            using var ms = new MemoryStream();
            entryStream.CopyTo(ms);
            bytes = ms.ToArray();
            return true;
        }
    }

    public static bool TryReadFunctionSlice(string path, int targetLineNo, System.Text.Encoding fallbackEncoding, out string[] lines)
    {
        if (string.IsNullOrEmpty(path) || targetLineNo < 0)
        {
            lines = [];
            return false;
        }
        string fullPath = NormalizePath(path);
        lock (SyncLock)
        {
            if (!Entries.TryGetValue(fullPath, out var entryRef))
            {
                lines = [];
                return false;
            }
            using var entryStream = entryRef.Entry.Open();
            using var sr = new StreamReader(entryStream, fallbackEncoding, detectEncodingFromByteOrderMarks: true, bufferSize: 4096);
            for (int i = 0; i < targetLineNo; i++)
            {
                if (sr.ReadLine() is null)
                {
                    lines = [];
                    return false;
                }
            }
            string? header = sr.ReadLine();
            if (header is null || !header.AsSpan().TrimStart().StartsWith("@"))
            {
                lines = [];
                return false;
            }
            var slice = new List<string>(32) { header };
            bool inContinuation = false;
            string? line;
            while ((line = sr.ReadLine()) is not null)
            {
                ReadOnlySpan<char> trimmed = line.AsSpan().Trim();
                if (!inContinuation)
                {
                    if (trimmed.StartsWith("@") && !trimmed.StartsWith("@\""))
                        break;
                    if (trimmed.SequenceEqual("{"))
                        inContinuation = true;
                }
                else if (trimmed.SequenceEqual("}"))
                {
                    inContinuation = false;
                }
                slice.Add(line);
            }
            lines = [.. slice];
            return true;
        }
    }

    public static bool TryOpenStreamReader(string path, System.Text.Encoding fallbackEncoding, out StreamReader? reader)
    {
        if (string.IsNullOrEmpty(path))
        {
            reader = null;
            return false;
        }
        string fullPath = NormalizePath(path);
        lock (SyncLock)
        {
            if (!Entries.TryGetValue(fullPath, out var entryRef))
            {
                reader = null;
                return false;
            }
            var entryStream = entryRef.Entry.Open();
            reader = new StreamReader(entryStream, fallbackEncoding, detectEncodingFromByteOrderMarks: true, bufferSize: 4096, leaveOpen: false);
            return true;
        }
    }

    public static bool Contains(string path)
    {
        if (string.IsNullOrEmpty(path)) return false;
        string fullPath = NormalizePath(path);
        lock (SyncLock)
        {
            return Entries.ContainsKey(fullPath);
        }
    }

    public static bool TryGetLength(string path, out long length)
    {
        if (string.IsNullOrEmpty(path))
        {
            length = 0;
            return false;
        }
        string fullPath = NormalizePath(path);
        lock (SyncLock)
        {
            if (Entries.TryGetValue(fullPath, out var entryRef))
            {
                length = entryRef.Length;
                return true;
            }
            length = 0;
            return false;
        }
    }

    public static List<KeyValuePair<string, string>> GetFiles(string rootdir, string pattern, bool toponly, bool sort)
    {
        string normalizedRoot = Path.GetFullPath(rootdir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        string prefix = normalizedRoot + Path.DirectorySeparatorChar;
        string? extFilter = pattern.StartsWith("*.", StringComparison.Ordinal) ? pattern[1..] : null;
        var results = new List<KeyValuePair<string, string>>();

        lock (SyncLock)
        {
            foreach (var kv in Entries)
            {
                string fullPath = kv.Key;
                if (!fullPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    continue;
                string rel = fullPath[prefix.Length..];
                if (toponly && (rel.Contains(Path.DirectorySeparatorChar) || rel.Contains(Path.AltDirectorySeparatorChar)))
                    continue;
                string ext = Path.GetExtension(fullPath);
                if (ext.Length > 4)
                    continue;
                if (extFilter != null && !ext.Equals(extFilter, StringComparison.OrdinalIgnoreCase))
                    continue;
                results.Add(new KeyValuePair<string, string>(rel, fullPath));
            }
        }

        if (sort)
        {
            results.Sort((a, b) => StringComparer.Ordinal.Compare(a.Key, b.Key));
        }
        return results;
    }
}
#endif

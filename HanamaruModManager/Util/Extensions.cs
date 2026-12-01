using System.IO.Compression;

namespace HanamaruModManager.Util
{
    static class Extensions
    {
        public static void ExtractToDirectorySafe(this ZipArchive archive, string destination, long maxTotalSize, int maxEntryCount, long maxEntrySize)
        {
            if (archive.Entries.Count > maxEntryCount)
            {
                throw new InvalidOperationException("Archive contains an excessive number of entries.");
            }

            long total = 0;
            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                total = checked(total + entry.Length);
                if (total > maxTotalSize)
                {
                    throw new InvalidOperationException("Archive total decompressed size exceeds the allowed limit.");
                }
                entry.ExtractToFileSafe(Path.Combine(destination, entry.FullName), maxEntrySize);
            }
        }

        public static void ExtractToFileSafe(this ZipArchiveEntry entry, string destination, long maxEntrySize)
        {
            if (entry.Length > maxEntrySize)
            {
                throw new InvalidOperationException($"Entry '{entry.FullName}' is {entry.Length} bytes, exceeding the allowed limit.");
            }
            if (entry.FullName.EndsWith('/') || entry.FullName.EndsWith('\\'))
            {
                Directory.CreateDirectory(destination);
            }
            else
            {
                entry.ExtractToFile(destination);
            }
        }

        /**
         * <summary>Searches for the specified object and returns the zero-based index of the first occurrence within the entire List<T>.
         * 
         * Returns:
         *     The zero-based index of the first occurrence of item within the entire List<T>, if found; otherwise, -1.</summary>
         * 
         */
        public static int IndexOf<T>(this IReadOnlyList<T> self, T elementToFind)
        {
            int i = 0;
            foreach (T element in self)
            {
                if (Equals(element, elementToFind))
                    return i;
                i++;
            }
            return -1;
        }

        /**
         * <summary>Searches for an element that matches the conditions defined by the specified predicate, and returns the first occurrence within the entire <see cref="List"/><T>.
         * 
         * Returns:
         *     The first element that matches the conditions defined by the specified predicate, if found; otherwise, the default value for type T.</summary>
         * 
         */
        public static T? Find<T>(this IReadOnlyList<T> self, Predicate<T> match)
        {
            int i = 0;
            foreach (T element in self)
            {
                if (match.Invoke(element))
                    return element;
                i++;
            }
            return default;
        }

    }
}

using System;
using System.IO;

namespace Cdq.Core.Export
{
    public static class SafeFile
    {
        /// <summary>
        /// Copies a file without ever overwriting an existing file.
        /// Returns the path actually written.
        /// </summary>
        public static string CopyUnique(string source, string destination)
        {
            if (!File.Exists(source))
                throw new FileNotFoundException(
                    "Fichier source introuvable.", source);

            string target = UniquePath(destination);
            File.Copy(source, target, false);
            return target;
        }

        public static string UniquePath(string path)
        {
            if (!File.Exists(path))
                return path;

            string directory = Path.GetDirectoryName(path) ?? string.Empty;
            string name = Path.GetFileNameWithoutExtension(path);
            string extension = Path.GetExtension(path);

            for (int i = 2; i < 10000; i++)
            {
                string candidate = Path.Combine(
                    directory, name + "_" + i + extension);
                if (!File.Exists(candidate))
                    return candidate;
            }

            throw new IOException(
                "Impossible de trouver un nom de fichier libre pour « " + path + " ».");
        }
    }
}

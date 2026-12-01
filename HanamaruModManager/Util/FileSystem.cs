using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HanamaruModManager.Util
{
    public static class FileSystem
    {
        public static void CopyDirectory(string source, string destination, bool recursive = false)
        {
            var dir = new DirectoryInfo(source);
            if (!dir.Exists)
                throw new DirectoryNotFoundException($"Source Directory not found: {dir.FullName}");
            DirectoryInfo[] subdirectories = dir.GetDirectories();
            Directory.CreateDirectory(destination);
            foreach (FileInfo file in dir.GetFiles())
            {
                string target_path = Path.Combine(destination, file.Name);
                file.CopyTo(target_path, true);
            }
            if (recursive)
            {
                foreach (DirectoryInfo subDir in subdirectories)
                {
                    string target_path = Path.Combine(destination, subDir.Name);
                    CopyDirectory(subDir.FullName, target_path, true);
                }
            }
        }
    }
}

using System.IO;

namespace Project1
{
    public static class FileUtils
    {
        public static string ReadLastLine(string path)
        {
            var l = File.ReadAllLines(path);
            return l[l.Length - 1];
        }

        public static bool IsPathValid(string path)
        {
            return path.IndexOfAny(Path.GetInvalidPathChars()) == -1;
        }

        public static bool IsFileNameValid(string name)
        {
            return name.IndexOfAny(Path.GetInvalidFileNameChars()) == -1;
        }

        public static bool IsFileDirectory(string path)
        {
            return Directory.Exists(path);
        }

        public static bool IsFileReadOnly(string path)
        {
            return (File.GetAttributes(path) & FileAttributes.ReadOnly) != 0;
        }
    }
}
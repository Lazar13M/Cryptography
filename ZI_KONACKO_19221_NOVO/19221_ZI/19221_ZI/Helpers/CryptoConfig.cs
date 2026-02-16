namespace _19221_ZI.Helpers
{
    public static class CryptoConfig
    {
        public const int DEFAULT_PORT = 9999;
        public const string DEFAULT_ENCRYPTION_KEY = "MySecureKey123";
        public const int KEY_SIZE = 16;
        public const int XTEA_BLOCK_SIZE = 8;
        public const int XTEA_ROUNDS = 32;

        public static string GetProjectBaseDirectory()
        {
            string baseDir = AppContext.BaseDirectory;

            if (baseDir.Contains("bin"))
            {
                DirectoryInfo? dir = new DirectoryInfo(baseDir);
                while (dir != null && dir.Name != "bin")
                {
                    dir = dir.Parent;
                }
                if (dir?.Parent != null)
                {
                    return dir.Parent.FullName;
                }
            }

            return baseDir;
        }

        public static string GetDesktopPath()
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        }

        public static string GetLogsDirectory()
        {
            string path = Path.Combine(GetProjectBaseDirectory(), "Logs");
            EnsureDirectoryExists(path);
            return path;
        }

        public static string GetOriginalFilesDirectory()
        {
            string path = Path.Combine(GetProjectBaseDirectory(), "Files", "Original");
            EnsureDirectoryExists(path);
            return path;
        }

        public static string GetEncryptedFilesDirectory()
        {
            string path = Path.Combine(GetProjectBaseDirectory(), "Files", "Encrypted");
            EnsureDirectoryExists(path);
            return path;
        }

        public static string GetDecryptedFilesDirectory()
        {
            string path = Path.Combine(GetProjectBaseDirectory(), "Files", "Decrypted");
            EnsureDirectoryExists(path);
            return path;
        }

        public static string GetReceivedFilesDirectory()
        {
            string path = Path.Combine(GetProjectBaseDirectory(), "Files", "Received");
            EnsureDirectoryExists(path);
            return path;
        }

        public static string GetWatchDirectory()
        {
            string path = Path.Combine(GetProjectBaseDirectory(), "Files", "Watch");
            EnsureDirectoryExists(path);
            return path;
        }

        public static string GetTempDirectory()
        {
            string path = Path.Combine(GetProjectBaseDirectory(), "Files", "Temp");
            EnsureDirectoryExists(path);
            return path;
        }

        public static void EnsureDirectoryExists(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        public static void InitializeAllDirectories()
        {
            GetOriginalFilesDirectory();
            GetEncryptedFilesDirectory();
            GetDecryptedFilesDirectory();
            GetReceivedFilesDirectory();
            GetLogsDirectory();
            GetWatchDirectory();
            GetTempDirectory();
        }

        public static bool IsValidKey(string key)
        {
            return !string.IsNullOrWhiteSpace(key) && key.Length >= 8;
        }

        public static string GenerateRandomKey(int length = 16)
        {
            const string charset = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
            var random = new Random();

            return new string(Enumerable.Range(0, length)
                .Select(_ => charset[random.Next(charset.Length)])
                .ToArray());
        }

        public static string FormatFileSize(long bytes)
        {
            const double bytesPerUnit = 1024.0;
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            double size = bytes;
            int unitIndex = 0;

            while (size >= bytesPerUnit && unitIndex < units.Length - 1)
            {
                size /= bytesPerUnit;
                unitIndex++;
            }

            return $"{size:F2} {units[unitIndex]}";
        }
    }
}

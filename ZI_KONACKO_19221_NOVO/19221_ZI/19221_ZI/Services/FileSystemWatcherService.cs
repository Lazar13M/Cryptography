namespace _19221_ZI.Services
{
    public class FileSystemWatcherService : IDisposable
    {
        private FileSystemWatcher? _watcher;
        private readonly ILogger _logger;
        private readonly FileEncryptionService _encryptionService;
        private readonly HashSet<string> _processingFiles = new();

        private string _outputDirectory;
        private string _encryptionKey;
        private CryptoService.EncryptionMethod _encryptionMethod;

        public event EventHandler<string>? FileDetected;

        public FileSystemWatcherService(
            ILogger logger,
            FileEncryptionService encryptionService,
            string outputDirectory,
            string encryptionKey = "DefaultKey123456",
            CryptoService.EncryptionMethod encryptionMethod = CryptoService.EncryptionMethod.XTEA_CBC)
        {
            _logger = logger;
            _encryptionService = encryptionService;
            _outputDirectory = outputDirectory;
            _encryptionKey = encryptionKey;
            _encryptionMethod = encryptionMethod;
        }

        public void Configure(string outputDirectory, string encryptionKey, CryptoService.EncryptionMethod method)
        {
            _outputDirectory = outputDirectory;
            _encryptionKey = encryptionKey;
            _encryptionMethod = method;
            _logger.Log($"FSW configured: OutputDir={outputDirectory}, Algorithm={method}", LogLevel.Info);
        }

        public void Start(string watchPath)
        {
            try
            {
                if (!Directory.Exists(watchPath))
                {
                    _logger.Log($"Watch path does not exist: {watchPath}", LogLevel.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(_outputDirectory))
                {
                    _logger.Log("FSW output directory is not configured", LogLevel.Error);
                    return;
                }

                if (!Directory.Exists(_outputDirectory))
                    Directory.CreateDirectory(_outputDirectory);

                _watcher = new FileSystemWatcher(watchPath)
                {
                    NotifyFilter = NotifyFilters.FileName,
                    Filter = "*.*"
                };

                _watcher.Created += OnFileCreated;
                _watcher.EnableRaisingEvents = true;

                _logger.Log($"File System Watcher started for: {watchPath}", LogLevel.Success);
                _logger.Log($"FSW output: {_outputDirectory}, Key: {_encryptionKey}, Algorithm: {_encryptionMethod}", LogLevel.Info);
            }
            catch (Exception ex)
            {
                _logger.Log($"FSW start error: {ex.Message}", LogLevel.Error);
            }
        }

        public void Stop()
        {
            if (_watcher != null)
            {
                _watcher.EnableRaisingEvents = false;
                _watcher.Dispose();
                _watcher = null;
                _logger.Log("File System Watcher stopped", LogLevel.Success);
            }
        }

        private void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            lock (_processingFiles)
            {
                if (_processingFiles.Contains(e.FullPath))
                    return;
                _processingFiles.Add(e.FullPath);
            }

            try
            {
                WaitForFileReady(e.FullPath);

                if (!File.Exists(e.FullPath))
                    return;

                _logger.Log($"New file detected: {e.Name}", LogLevel.Info);
                FileDetected?.Invoke(this, e.FullPath);

                string originalFileName = Path.GetFileName(e.FullPath);
                string outputPath = Path.Combine(_outputDirectory, $"ENC_{originalFileName}.enc");

                _logger.Log($"Encoding file: {e.Name} with {_encryptionMethod}", LogLevel.Info);

                _encryptionService.EncryptAndSaveFile(
                    e.FullPath,
                    outputPath,
                    _encryptionKey,
                    _encryptionMethod);

                _logger.Log($"File auto-encrypted: {Path.GetFileName(outputPath)}", LogLevel.Success);
            }
            catch (Exception ex)
            {
                _logger.Log($"FSW processing error for {e.Name}: {ex.Message}", LogLevel.Error);
            }
            finally
            {
                lock (_processingFiles)
                {
                    _processingFiles.Remove(e.FullPath);
                }
            }
        }

        private void WaitForFileReady(string filePath, int maxRetries = 30)
        {
            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.None))
                    {
                        return;
                    }
                }
                catch (IOException)
                {
                    Thread.Sleep(500);
                }
            }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}

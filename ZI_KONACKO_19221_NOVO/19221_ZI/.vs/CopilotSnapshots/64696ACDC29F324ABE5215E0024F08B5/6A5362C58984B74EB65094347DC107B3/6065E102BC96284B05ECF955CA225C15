using _19221_ZI.Helpers;
using _19221_ZI.Models;
using _19221_ZI.Cryptography;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using CryptoConfig = _19221_ZI.Helpers.CryptoConfig;

namespace _19221_ZI.Services
{
    public class NetworkService : IDisposable
    {
        private readonly ILogger _logger;
        private readonly FileEncryptionService _encryptionService;
        private TcpListener? _listener;
        private CancellationTokenSource? _cancellationTokenSource;
        private Task? _listenTask;
        private bool _isServerRunning = false;

        public string CurrentDecryptionKey { get; set; } = "";

        public event EventHandler<(string remoteAddress, string fileName)>? FileReceived;

        public NetworkService(ILogger logger, FileEncryptionService encryptionService)
        {
            _logger = logger;
            _encryptionService = encryptionService;
        }

        public void StartServer(int port, string decryptionKey)
        {
            if (_isServerRunning) return;

            try
            {
                CurrentDecryptionKey = decryptionKey;
                _listener = new TcpListener(IPAddress.Any, port);
                _listener.Start();
                _cancellationTokenSource = new CancellationTokenSource();
                _isServerRunning = true;

                _logger.Log($"SERVER STARTED on port {port}", LogLevel.Success);
                _logger.Log($"Decryption Key: {decryptionKey}", LogLevel.Info);
                _logger.Log($"Hash Verification: BLAKE-256", LogLevel.Info);

                _listenTask = Task.Run(() => ListenForConnections(_cancellationTokenSource.Token));
            }
            catch (Exception ex)
            {
                _isServerRunning = false;
                _logger.Log($"Server start error: {ex.Message}", LogLevel.Error);
            }
        }

        public void StopServer()
        {
            if (!_isServerRunning) return;
            _isServerRunning = false;
            _cancellationTokenSource?.Cancel();
            try { _listener?.Stop(); } catch { }
            _logger.Log("SERVER STOPPED", LogLevel.Success);
        }

        private async Task ListenForConnections(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested && _isServerRunning)
            {
                try
                {
                    var client = await _listener!.AcceptTcpClientAsync(ct);
                    _ = HandleClientAsync(client, ct);
                }
                catch { break; }
            }
        }

        private async Task HandleClientAsync(TcpClient client, CancellationToken ct)
        {
            string remoteEndpoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";

            using (client)
            using (var stream = client.GetStream())
            {
                try
                {
                    _logger.Log($"CLIENT CONNECTED: {remoteEndpoint}", LogLevel.Info);

                    byte[] nameLengthBytes = new byte[4];
                    await stream.ReadExactlyAsync(nameLengthBytes, 0, 4, ct);
                    int fileNameLength = BitConverter.ToInt32(nameLengthBytes, 0);

                    byte[] fileNameBytes = new byte[fileNameLength];
                    await stream.ReadExactlyAsync(fileNameBytes, 0, fileNameLength, ct);
                    string fileName = System.Text.Encoding.UTF8.GetString(fileNameBytes);

                    byte[] fileSizeBytes = new byte[8];
                    await stream.ReadExactlyAsync(fileSizeBytes, 0, 8, ct);
                    long fileSize = BitConverter.ToInt64(fileSizeBytes, 0);

                    _logger.Log($"Receiving: {fileName} ({CryptoConfig.FormatFileSize(fileSize)})", LogLevel.Info);

                    string receivedDir = CryptoConfig.GetReceivedFilesDirectory();
                    string tempEncryptedPath = Path.Combine(receivedDir, $"ENC_{fileName}.enc");

                    using (var fileStream = new FileStream(tempEncryptedPath, FileMode.Create))
                    {
                        byte[] buffer = new byte[81920];
                        long totalRead = 0;
                        while (totalRead < fileSize)
                        {
                            int bytesToRead = (int)Math.Min(buffer.Length, fileSize - totalRead);
                            int read = await stream.ReadAsync(buffer, 0, bytesToRead, ct);
                            if (read == 0) break;
                            await fileStream.WriteAsync(buffer, 0, read, ct);
                            totalRead += read;
                        }
                    }

                    _logger.Log("File received and saved", LogLevel.Success);

                    var result = await ProcessReceivedFileAsync(fileName, tempEncryptedPath);

                    string response = result.success ? "OK" : $"ERROR:{result.message}";
                    byte[] responseBytes = System.Text.Encoding.UTF8.GetBytes(response);
                    await stream.WriteAsync(responseBytes, 0, responseBytes.Length, ct);

                    _logger.Log($"Response: {response}", result.success ? LogLevel.Success : LogLevel.Error);
                }
                catch (Exception ex)
                {
                    _logger.Log($"Error: {ex.Message}", LogLevel.Error);
                    try
                    {
                        byte[] errorResponse = System.Text.Encoding.UTF8.GetBytes($"ERROR:{ex.Message}");
                        await stream.WriteAsync(errorResponse, 0, errorResponse.Length, ct);
                    }
                    catch { }
                }
            }
        }

        private async Task<(bool success, string message)> ProcessReceivedFileAsync(string originalFileName, string encryptedFilePath)
        {
            string decryptedDir = CryptoConfig.GetDecryptedFilesDirectory();
            string decryptedFilePath = Path.Combine(decryptedDir, $"DEC_{originalFileName}");

            try
            {
                _logger.Log($"Processing file with key: {CurrentDecryptionKey}...", LogLevel.Info);

                FileMetadata? metadata = null;
                CryptoService.EncryptionMethod algorithm = CryptoService.EncryptionMethod.XTEA_CBC;
                string expectedHash = "";

                try
                {
                    using (var fs = new FileStream(encryptedFilePath, FileMode.Open))
                    {
                        byte[] lengthBytes = new byte[4];
                        fs.Read(lengthBytes, 0, 4);
                        if (BitConverter.IsLittleEndian) Array.Reverse(lengthBytes);
                        int metadataLength = BitConverter.ToInt32(lengthBytes, 0);

                        byte[] metadataBytes = new byte[metadataLength];
                        fs.Read(metadataBytes, 0, metadataLength);
                        string metadataJson = System.Text.Encoding.UTF8.GetString(metadataBytes);
                        metadata = FileMetadata.FromJson(metadataJson);

                        if (metadata != null)
                        {
                            if (Enum.TryParse<CryptoService.EncryptionMethod>(metadata.EncryptionAlgorithm, out var parsedAlgo))
                            {
                                algorithm = parsedAlgo;
                            }
                            expectedHash = metadata.Hash ?? "";

                            _logger.Log($"Metadata: Algorithm={algorithm}, HashAlgo={metadata.HashAlgorithm}", LogLevel.Info);
                            _logger.Log($"Expected BLAKE Hash: {expectedHash.Substring(0, Math.Min(16, expectedHash.Length))}...", LogLevel.Info);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.Log($"Warning: Could not read metadata: {ex.Message}", LogLevel.Warning);
                }

                _logger.Log($"Decrypting with {algorithm}...", LogLevel.Info);

                _encryptionService.DecryptAndSaveFile(
                    encryptedFilePath,
                    decryptedFilePath,
                    CurrentDecryptionKey,
                    algorithm
                );

                if (!string.IsNullOrEmpty(expectedHash))
                {
                    _logger.Log("Verifying BLAKE hash...", LogLevel.Info);

                    byte[] decryptedData = await File.ReadAllBytesAsync(decryptedFilePath);
                    string actualHash = BLAKEHash.HashToHex(decryptedData);

                    _logger.Log($"Actual BLAKE Hash: {actualHash.Substring(0, Math.Min(16, actualHash.Length))}...", LogLevel.Info);

                    bool hashMatch = (actualHash == metadata!.Hash);

                    if (hashMatch)
                    {
                        _logger.Log("BLAKE HASH VERIFICATION PASSED!", LogLevel.Success);
                    }
                    else
                    {
                        _logger.Log("BLAKE HASH VERIFICATION FAILED!", LogLevel.Error);
                        _logger.Log($"Expected: {expectedHash}", LogLevel.Error);
                        _logger.Log($"Actual:   {actualHash}", LogLevel.Error);

                        try { if (File.Exists(decryptedFilePath)) File.Delete(decryptedFilePath); } catch { }

                        return (false, "Hash verification failed - file may be corrupted or wrong key");
                    }
                }
                else
                {
                    _logger.Log("No hash in metadata - skipping verification", LogLevel.Warning);
                }

                _logger.Log($"File decrypted and verified: {decryptedFilePath}", LogLevel.Success);
                FileReceived?.Invoke(this, ("Verified", Path.GetFileName(decryptedFilePath)));

                return (true, $"Successfully decrypted and verified: {Path.GetFileName(decryptedFilePath)}");
            }
            catch (CryptographicException)
            {
                _logger.Log("Decryption failed - wrong key provided", LogLevel.Error);
                CleanupFailedFile(decryptedFilePath);
                return (false, "Decryption failed: Wrong key or corrupted data");
            }
            catch (InvalidOperationException ex) when (ex.InnerException is CryptographicException)
            {
                _logger.Log("Decryption failed - wrong key provided", LogLevel.Error);
                CleanupFailedFile(decryptedFilePath);
                return (false, "Decryption failed: Wrong key");
            }
            catch (Exception ex)
            {
                _logger.Log($"Decryption FAILED: {ex.Message}", LogLevel.Error);
                CleanupFailedFile(decryptedFilePath);
                return (false, $"Decryption error: {ex.Message}");
            }
        }

        private void CleanupFailedFile(string filePath)
        {
            try { if (File.Exists(filePath)) File.Delete(filePath); } catch { }
        }

        public async Task SendFileAsync(
            string remoteHost,
            int remotePort,
            string sourceFilePath,
            string encryptionKey,
            CryptoService.EncryptionMethod encryptionMethod,
            CryptoService cryptoService)
        {
            string fileName = Path.GetFileName(sourceFilePath);
            string encryptedDir = CryptoConfig.GetEncryptedFilesDirectory();
            string tempEncryptedPath = Path.Combine(CryptoConfig.GetTempDirectory(), $"SEND_{Guid.NewGuid()}.enc");
            string permanentEncryptedPath = Path.Combine(encryptedDir, $"ENC_{fileName}.enc");

            try
            {
                _logger.Log("SENDING FILE TO SERVER", LogLevel.Info);
                _logger.Log($"Source: {sourceFilePath}", LogLevel.Info);
                _logger.Log($"Server: {remoteHost}:{remotePort}", LogLevel.Info);
                _logger.Log($"Algorithm: {encryptionMethod}", LogLevel.Info);
                _logger.Log("Hash: BLAKE-256", LogLevel.Info);

                _logger.Log("Encrypting and generating BLAKE hash...", LogLevel.Info);
                _encryptionService.EncryptAndSaveFile(sourceFilePath, tempEncryptedPath, encryptionKey, encryptionMethod);

                File.Copy(tempEncryptedPath, permanentEncryptedPath, overwrite: true);
                _logger.Log($"Encrypted copy: {permanentEncryptedPath}", LogLevel.Success);

                _logger.Log("Sending to server...", LogLevel.Info);
                byte[] encryptedBytes = await File.ReadAllBytesAsync(tempEncryptedPath);

                using (TcpClient client = new TcpClient())
                {
                    await client.ConnectAsync(remoteHost, remotePort);
                    using (NetworkStream stream = client.GetStream())
                    {
                        byte[] fileNameBytes = System.Text.Encoding.UTF8.GetBytes(fileName);
                        await stream.WriteAsync(BitConverter.GetBytes(fileNameBytes.Length), 0, 4);
                        await stream.WriteAsync(fileNameBytes, 0, fileNameBytes.Length);
                        await stream.WriteAsync(BitConverter.GetBytes((long)encryptedBytes.Length), 0, 8);
                        await stream.WriteAsync(encryptedBytes, 0, encryptedBytes.Length);

                        _logger.Log($"Sent {CryptoConfig.FormatFileSize(encryptedBytes.Length)}", LogLevel.Success);

                        _logger.Log("Waiting for server response...", LogLevel.Info);
                        byte[] responseBuffer = new byte[1024];
                        int responseLength = await stream.ReadAsync(responseBuffer, 0, responseBuffer.Length);
                        string serverResponse = System.Text.Encoding.UTF8.GetString(responseBuffer, 0, responseLength);

                        if (serverResponse.StartsWith("OK"))
                        {
                            _logger.Log("Server confirmed decryption and hash verification!", LogLevel.Success);
                        }
                        else if (serverResponse.StartsWith("ERROR:"))
                        {
                            string errorMessage = serverResponse.Substring("ERROR:".Length);
                            _logger.Log($"Server error: {errorMessage}", LogLevel.Error);
                            throw new InvalidOperationException($"Server error: {errorMessage}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Log($"Send error: {ex.Message}", LogLevel.Error);
                throw;
            }
            finally
            {
                try { if (File.Exists(tempEncryptedPath)) File.Delete(tempEncryptedPath); } catch { }
            }
        }

        public void Dispose()
        {
            StopServer();
            _cancellationTokenSource?.Dispose();
        }
    }
}
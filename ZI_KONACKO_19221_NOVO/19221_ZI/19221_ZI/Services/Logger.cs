namespace _19221_ZI.Services
{
    public enum LogLevel
    {
        Info,
        Warning,
        Error,
        Success
    }

    public interface ILogger
    {
        void Log(string message, LogLevel level = LogLevel.Info);
        List<string> GetLogs();
        void ClearLogs();
    }

    public class Logger : ILogger
    {
        private readonly List<string> _logs = new List<string>();
        private readonly string _logFilePath;

        public Logger(string logDirectory)
        {
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            _logFilePath = Path.Combine(logDirectory, $"log_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt");
        }

        public void Log(string message, LogLevel level = LogLevel.Info)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string logEntry = $"[{timestamp}] [{level}] {message}";

            _logs.Add(logEntry);

            try
            {
                File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
            }
            catch { }
        }

        public List<string> GetLogs()
        {
            return new List<string>(_logs);
        }

        public void ClearLogs()
        {
            _logs.Clear();
        }
    }
}

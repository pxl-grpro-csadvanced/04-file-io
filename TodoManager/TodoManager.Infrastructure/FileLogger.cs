using System;
using System.IO;

namespace TodoManager.Infrastructure
{
    public class FileLogger
    {
        private readonly string _filePath = "log.txt";

        public FileLogger()
        {
            if (!File.Exists(_filePath))
            {
                File.Create(_filePath);
            }
        }

        public void Log(string action, string message)
        {
            string logLine =
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {action} | {message}";

            using (StreamWriter writer = new StreamWriter(_filePath, true))
            {
                writer.WriteLine(logLine);
            }
        }

        public void LogError(Exception ex)
        {
            this.Log("ERROR", ex.Message);
        }
    }
}
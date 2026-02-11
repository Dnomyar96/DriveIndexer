using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriveIndexer
{
    internal static class Logger
    {
        private static List<string> _logMessages = [];

        public static void Log(string message)
        {
            var logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";

            Console.WriteLine(logMessage);

            _logMessages.Add(logMessage);
        }

        public static void LogException(Exception ex)
        {
            Log($"Exception: {ex.Message}\nStack Trace: {ex.StackTrace}");
        }

        public static void LogException(string message, Exception ex)
        {
            Log(message);
            Log($"Exception: {ex.Message}\nStack Trace: {ex.StackTrace}");
        }

        public static void SaveFile(AppSettings appSettings)
        {
            Directory.CreateDirectory(appSettings.LogFileDir);

            var logFilePath = Path.Combine(appSettings.LogFileDir, $"log_{DateTime.Now:yyyy-MM-dd_HHmmss}.txt");

            File.WriteAllLines(logFilePath, _logMessages);
        }
    }
}

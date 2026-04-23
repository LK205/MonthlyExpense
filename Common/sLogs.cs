using System;
using System.IO;

namespace MonthlyExpense.Common
{
    public class sLogs
    {
        public static void Write(string Message)
        {
            try
            {
                DateTime now = DateTime.Now;

                string logsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
                string monthDirectory = Path.Combine(logsDirectory, now.ToString("yyyy-MM"));

                Directory.CreateDirectory(monthDirectory);

                string logFilePath = Path.Combine(monthDirectory, now.ToString("dd") + ".txt");

                string logMessage = $"[{now}] {Message}\n\n";

                using (var stream = new FileStream(logFilePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                using (var writer = new StreamWriter(stream))
                {
                    writer.WriteLine(logMessage);
                }
            }
            catch (Exception)
            {
            }
        }
    }
}

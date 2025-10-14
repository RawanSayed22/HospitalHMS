using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalHMS.Utilities
{
    /// <summary>
    /// Implements logging functionality for the Utility partial class.
    /// </summary>
    public static partial class Utility
    {
        /// <summary>
        /// Logs an action to a file (log.txt) with timestamp and message.
        /// </summary>
        static partial void LogAction(string message)
        {
            try
            {
                string logFile = "log.txt";

                // Create the file if it doesn't exist
                if (!File.Exists(logFile))
                {
                    File.Create(logFile).Close();
                }

                // Prepare line with timestamp
                string logLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";

                // Append to file
                File.AppendAllText(logFile, logLine + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing log: {ex.Message}");
            }
        }
    }
}

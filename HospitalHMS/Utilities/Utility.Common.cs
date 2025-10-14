using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalHMS.Utilities
{
    /// <summary>
    /// Provides common helper methods for generating IDs, formatting, and printing.
    /// </summary>
    public static partial class Utility
    {
        private static int _counter = 1000; // Counter for GenerateId()

        /// <summary>
        /// Generates a unique ID string like "BILL-1001".
        /// Uses thread-safe increment.
        /// </summary>
        public static string GenerateId(string prefix)
        {
            int id = Interlocked.Increment(ref _counter);
            return $"{prefix}-{id}";
        }

        /// <summary>
        /// Formats a decimal amount as currency in EGP.
        /// </summary>
        public static string FormatCurrency(decimal amount)
        {
            return $"EGP {amount:F2}";
        }

        /// <summary>
        /// Prints a separator line with customizable character and length.
        /// </summary>
        public static void PrintSeparator(char symbol = '-', int length = 40)
        {
            Console.WriteLine(new string(symbol, length));
        }

        /// <summary>
        /// Prints a formatted title section in console output.
        /// </summary>
        public static void Title(string message)
        {
            PrintSeparator('=');
            Console.WriteLine($"*** {message.ToUpper()} ***");
            PrintSeparator('=');
        }

        /// <summary>
        /// Declares a partial method that will be implemented in another file.
        /// </summary>
        static partial void LogAction(string message);

        /// <summary>
        /// Records an action (calls LogAction implemented elsewhere).
        /// </summary>
        public static void RecordAction(string message)
        {
            LogAction(message);
        }
    }
}

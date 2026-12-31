using System;
using System.IO;

namespace Project_Tracker_App
{
    // Save task activities in a TXT file
    public class FileLogger : TaskLogger
    {
        // Location of the log file.
        private readonly string filePath = "activity_log.txt";

        // Records a message with the current date and time.
        public void Log(string message)
        {
            // Check that the message is not empty.
            if (string.IsNullOrWhiteSpace(message))
                return;

            try
            {
                // Add date and time to the message
                string logMessage =
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    + " - " + message + Environment.NewLine;

                // Write the message to the file
                File.AppendAllText(filePath, logMessage);
            }
            catch (IOException ex)
            {
                // Handle file writing errors
                Console.WriteLine("Logging error: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                // Handle permission errors
                Console.WriteLine("Permission error while writing log: "
                    + ex.Message);
            }
        }
    }
}

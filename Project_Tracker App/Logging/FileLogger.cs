using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Project_Tracker_App
{
    // Save task activities in a TXT file
    public class FileLogger : TaskLogger
    {
        public void Log(string message)
        {
            try
            {
                File.AppendAllText("activity_log.txt",
                    DateTime.Now + " - " + message + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Logging error: " + ex.Message);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{
    // Saves overdue and upcoming tasks in a TXT file
    public class TextReportExporter : IReportExporter
    {
        private readonly string folder;

        public TextReportExporter(string baseFolder)
        {
            folder = Path.Combine(baseFolder, "reports");
        }

        // Create and save report
        public string Export(List<TaskItem> tasks, DateTime now)
        {
            if (tasks == null)
                throw new ArgumentNullException(nameof(tasks));

            List<string> lines = new List<string>();

            lines.Add("TASK & PROJECT TRACKER REPORT");
            lines.Add("Generated: " + now.ToString("yyyy-MM-dd HH:mm"));
            lines.Add("");

            // Add overdue tasks
            AddSection(lines, "OVERDUE TASKS",
                tasks.Where(t => t.IsOverdue(now)));

            // Add upcoming tasks
            AddSection(lines, "UPCOMING TASKS",
                tasks.Where(t => t.IsUpcoming(now)));

            // Create reports folder
            Directory.CreateDirectory(folder);

            // Save report to TXT file
            string path = Path.Combine(folder,
                "report_" + now.ToString("yyyyMMdd_HHmmssfff") + ".txt");

            File.WriteAllLines(path, lines);

            return path;
        }

        // Add tasks to each section
        private static void AddSection(
            List<string> lines,
            string heading,
            IEnumerable<TaskItem> found)
        {
            lines.Add(heading);

            int count = 0;

            // Show earliest deadline first
            foreach (TaskItem task in found.OrderBy(t => t.DueDate))
            {
                lines.Add(task.ToString());
                count++;
            }

            if (count == 0)
                lines.Add("None");

            lines.Add("");
        }
    }
}

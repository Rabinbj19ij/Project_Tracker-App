using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{
    // Interface for exporting task reports
    public interface IReportExporter
    {
        string Export(List<TaskItem> tasks, DateTime now);
    }
}

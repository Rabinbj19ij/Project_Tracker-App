using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{
    // Strategy pattern: each sort rule is its own class
    public interface ITaskSort
    {
        // True if "second" should come before "first"
        bool ShouldSwap(TaskItem first, TaskItem second);
    }

    // Earliest date first
    public class SortByDeadline : ITaskSort
    {
        public bool ShouldSwap(TaskItem first, TaskItem second)
        {
            return second.DueDate < first.DueDate;
        }
    }

    // High, then Medium, then Low
    public class SortByPriority : ITaskSort
    {
        public bool ShouldSwap(TaskItem first, TaskItem second)
        {
            return second.Priority > first.Priority;
        }
    }
}

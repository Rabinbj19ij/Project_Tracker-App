using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{
    // This class represents a task created to fix a software bug.
    public class BugTask : TaskItem
    {
        // Empty constructor used when loading task information.
        public BugTask()
        {
        }

        // Creates a bug task and sends its details to the parent class.
        public BugTask(int id, string title, string description,
                       string assignee, DateTime dueDate, Priority priority)
            : base(id, title, description, assignee, dueDate, priority)
        {
        }

        // Returns the task type as Bug.
        public override string TypeName
        {
            get { return "Bug"; }
        }
    }


}

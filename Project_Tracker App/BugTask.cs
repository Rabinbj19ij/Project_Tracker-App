using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{
  
        // Task for fixing software bugs
        public class BugTask : TaskItem
        {
            public BugTask() { }

            // Pass task details to the parent class
            public BugTask(int id, string title, string assignee,
                           DateTime dueDate, Priority priority)
                : base(id, title, assignee, dueDate, priority)
            {
            }

            public override string TypeName
            {
                get { return "Bug"; }
            }

            // Show bug tasks as upcoming within 10 days
            public override int WarningDays
            {
                get { return 10; }
            }
        }
    
}

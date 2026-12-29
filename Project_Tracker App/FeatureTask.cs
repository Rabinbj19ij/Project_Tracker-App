using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{
    // This is for normal work, like adding something new.
    // It gets all the details from TaskItem.
    public class FeatureTask : TaskItem
    {
        public FeatureTask() { }

        // Pass the details up to TaskItem
        public FeatureTask(int id, string title, string assignee, DateTime dueDate, Priority priority)
            : base(id, title, assignee, dueDate, priority) { }

        public override string TypeName { get { return "Feature"; } }
    }
}

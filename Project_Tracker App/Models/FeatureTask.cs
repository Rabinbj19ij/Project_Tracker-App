using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{

    // This class represents a task for adding or improving a feature.
    public class FeatureTask : TaskItem
    {
        // Empty constructor used when loading task information.
        public FeatureTask()
        {
        }

        // Creates a feature task and passes its details to TaskItem.
        public FeatureTask(int id, string title, string description,
                           string assignee, DateTime dueDate, Priority priority)
            : base(id, title, description, assignee, dueDate, priority)
        {
        }

        // Returns the task type as Feature.
        public override string TypeName
        {
            get { return "Feature"; }
        }
    }
}

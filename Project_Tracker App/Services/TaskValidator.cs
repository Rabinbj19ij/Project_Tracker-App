using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App.Services
{
    // Check task details
    public static class TaskValidator
    {
        public static void Check(string title, string description,
            string assignee, Priority priority)
        {
            // Check title
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title is required.");
            }

            // Check description
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Description is required.");
            }

            // Check assignee
            if (string.IsNullOrWhiteSpace(assignee))
            {
                throw new ArgumentException("Assignee is required.");
            }

            // Check priority
            if (!Enum.IsDefined(typeof(Priority), priority))
            {
                throw new ArgumentException("Invalid priority.");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{
    // This is the main class that contains common details and methods for all tasks.
    public abstract class TaskItem : IIdentifiable
    {
        // A task is considered upcoming if its deadline is within the next 7 days.
        public const int UpcomingDays = 7;

        // These properties store the basic information about a task.
        // Other classes can read them, but only this class can change their values.
        public int Id { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public string Assignee { get; private set; }
        public DateTime DueDate { get; private set; }
        public Priority Priority { get; private set; }
        public WorkStatus Status { get; private set; }

        // Each type of task provides its own name.
        public abstract string TypeName { get; }

        // Empty constructor used when creating a task object without initial values.
        protected TaskItem()
        {
        }

        // This constructor sets the details when a new task is created.
        protected TaskItem(int id, string title, string description, string assignee,
                           DateTime dueDate, Priority priority)
        {
            Id = id;
            Title = title;
            Description = description;
            Assignee = assignee;
            DueDate = dueDate.Date;
            Priority = priority;

            // Every new task starts with ToDo status.
            Status = WorkStatus.ToDo;
        }

        // This method allows the task status to be changed.
        public void ChangeStatus(WorkStatus status)
        {
            // Check that the given status is a valid WorkStatus value.
            if (!Enum.IsDefined(typeof(WorkStatus), status))
            {
                throw new ArgumentException("Invalid task status.");
            }

            Status = status;
        }

        // Checks whether a task has passed its deadline and is not completed.
        public bool IsOverdue(DateTime today)
        {
            return Status != WorkStatus.Done && DueDate.Date < today.Date;
        }

        // Checks whether a task is due today or within the next 7 days.
        public bool IsUpcoming(DateTime today)
        {
            return Status != WorkStatus.Done
                && DueDate.Date >= today.Date
                && DueDate.Date <= today.Date.AddDays(UpcomingDays);
        }

        // Returns the task details in a readable format.
        public override string ToString()
        {
            return $"#{Id} [{TypeName}] {Title} | {Assignee} | {DueDate:yyyy-MM-dd} | {Priority} | {Status}";
        }
    }
}

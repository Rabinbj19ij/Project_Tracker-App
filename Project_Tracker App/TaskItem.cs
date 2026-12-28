using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{

    // The parent class for all tasks
    public abstract class TaskItem : IIdentifiable
    {
        // What every task stores
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Assignee { get; set; }
        public DateTime DueDate { get; set; }
        public Priority Priority { get; set; }
        public WorkStatus Status { get; set; }

        // Each child class gives its own answer
        public abstract string TypeName { get; }
        public virtual int WarningDays { get { return 7; } }

        public TaskItem() { }

        // Creates a new task
        public TaskItem(int id, string title, string assignee, DateTime dueDate, Priority priority)
        {
            Id = id;
            Title = title;
            Assignee = assignee;
            DueDate = dueDate;
            Priority = priority;
            Status = WorkStatus.ToDo;
        }

        public void ChangeStatus(WorkStatus status)
        {
            Status = status;
        }

        // Late and not finished
        public bool IsOverdue(DateTime today)
        {
            return Status != WorkStatus.Done && DueDate.Date < today.Date;
        }

        // Due soon and not finished
        public bool IsUpcoming(DateTime today)
        {
            return Status != WorkStatus.Done && DueDate.Date >= today && DueDate.Date <= today.Date.AddDays(WarningDays);
        }

        // How a task is shown on screen
        public override string ToString()
        {
            return $"#{Id} [{TypeName}] {Title} | {Assignee} | {DueDate:yyyy-MM-dd} | {Priority} | {Status}";
        }
    }
}

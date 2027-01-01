using Project_Tracker_App.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{
    // Handles creating, updating, searching and sorting tasks.
    public class TaskService
    {
        private readonly ITaskRepository repository;
        private readonly TaskLogger logger;
        private List<TaskItem> tasks = new List<TaskItem>();

        public TaskService(ITaskRepository repository, TaskLogger logger)
        {
            this.repository = repository;
            this.logger = logger;
        }

        // Loads tasks from the JSON file.
        public void Load()
        {
            tasks = repository.Load() ?? new List<TaskItem>();
        }

        // Returns a copy of all tasks.
        public List<TaskItem> GetAll()
        {
            return new List<TaskItem>(tasks);
        }

        // Creates a new bug or feature task.
        public TaskItem Create(bool isBug, string title, string description,
            string assignee, DateTime dueDate, Priority priority)
        {
            TaskValidator.Check(title, description, assignee, priority);

            int id = tasks.Count == 0 ? 1 : tasks.Max(t => t.Id) + 1;

            TaskItem task;

            if (isBug)
            {
                task = new BugTask(id, title.Trim(), description.Trim(),
                    assignee.Trim(), dueDate, priority);
            }
            else
            {
                task = new FeatureTask(id, title.Trim(), description.Trim(),
                    assignee.Trim(), dueDate, priority);
            }

            tasks.Add(task);

            try
            {
                repository.Save(tasks);
            }
            catch
            {
                tasks.Remove(task);
                throw;
            }

            logger.Log($"Created task #{id}: {task.Title}");

            return task;
        }

        // Changes the status of an existing task.
        public void UpdateStatus(TaskItem task, WorkStatus status)
        {
            if (task == null || !tasks.Contains(task))
            {
                throw new ArgumentException("Task not found.");
            }

            if (!Enum.IsDefined(typeof(WorkStatus), status))
            {
                throw new ArgumentException("Invalid task status.");
            }

            WorkStatus oldStatus = task.Status;

            task.ChangeStatus(status);

            try
            {
                repository.Save(tasks);
            }
            catch
            {
                task.ChangeStatus(oldStatus);
                throw;
            }

            logger.Log($"Task #{task.Id} changed from {oldStatus} to {status}");
        }

        // Finds a task using its ID.
        public TaskItem FindById(int id)
        {
            foreach (TaskItem task in tasks)
            {
                if (task.Id == id)
                {
                    return task;
                }
            }

            return null;
        }

        // Searches tasks by title.
        public List<TaskItem> SearchByTitle(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return new List<TaskItem>();
            }

            return tasks.Where(t => Contains(t.Title, text)).ToList();
        }

        // Searches tasks by assignee.
        public List<TaskItem> SearchByAssignee(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return new List<TaskItem>();
            }

            return tasks.Where(t => Contains(t.Assignee, text)).ToList();
        }

        // Searches without checking capital letters.
        private static bool Contains(string value, string text)
        {
            return value != null &&
                value.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // Sorts a copy of the task list using bubble sort.
        public List<TaskItem> BubbleSort(ITaskSort rule)
        {
            if (rule == null)
            {
                throw new ArgumentNullException(nameof(rule));
            }

            List<TaskItem> list = GetAll();

            for (int pass = 0; pass < list.Count - 1; pass++)
            {
                for (int i = 0; i < list.Count - 1 - pass; i++)
                {
                    if (rule.ShouldSwap(list[i], list[i + 1]))
                    {
                        TaskItem temp = list[i];
                        list[i] = list[i + 1];
                        list[i + 1] = temp;
                    }
                }
            }

            return list;
        }

        // Sorts tasks by priority or due date using built-in sorting.
        public List<TaskItem> BuiltInSort(bool byPriority)
        {
            if (byPriority)
            {
                return tasks.OrderByDescending(t => t.Priority).ToList();
            }

            return tasks.OrderBy(t => t.DueDate).ToList();
        }
    }
}

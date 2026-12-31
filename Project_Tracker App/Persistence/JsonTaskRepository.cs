
using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Project_Tracker_App
{
    // Saves and loads tasks using a JSON file
    public class JsonTaskRepository : ITaskRepository
    {
        private readonly string filePath = "tasks.json";

        // Save all tasks
        public void Save(List<TaskItem> tasks)
        {
            if (tasks == null)
                throw new ArgumentException("Task list cannot be null.");

            // Check task IDs
            HashSet<int> ids = new HashSet<int>();

            foreach (TaskItem task in tasks)
            {
                if (task == null || task.Id <= 0 || !ids.Add(task.Id))
                    throw new ArgumentException("Invalid or duplicate task ID.");

                // Check task details
                if (string.IsNullOrWhiteSpace(task.Title) ||
                    string.IsNullOrWhiteSpace(task.Description) ||
                    string.IsNullOrWhiteSpace(task.Assignee))
                    throw new ArgumentException("Task details cannot be empty.");

                // Check priority and status
                if (!Enum.IsDefined(typeof(Priority), task.Priority) ||
                    !Enum.IsDefined(typeof(WorkStatus), task.Status))
                    throw new ArgumentException("Invalid priority or status.");
            }

            try
            {
                // Convert tasks to JSON
                string json = JsonConvert.SerializeObject(
                    tasks, Formatting.Indented,
                    new JsonSerializerSettings
                    {
                        Converters = { new TaskItemConverter() }
                    });

                // Write JSON to file
                File.WriteAllText(filePath, json);
            }
            catch (IOException ex)
            {
                throw new IOException("Cannot save tasks.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new UnauthorizedAccessException(
                    "No permission to save tasks.", ex);
            }
        }

        // Load tasks from JSON
        public List<TaskItem> Load()
        {
            // Return empty list if no file exists
            if (!File.Exists(filePath))
                return new List<TaskItem>();

            try
            {
                string json = File.ReadAllText(filePath);

                // Convert JSON into tasks
                List<TaskItem> tasks = JsonConvert.DeserializeObject<List<TaskItem>>(
                    json,
                    new JsonSerializerSettings
                    {
                        Converters = { new TaskItemConverter() }
                    });

                if (tasks == null)
                    throw new JsonSerializationException("Invalid task list.");

                // Check for duplicate IDs
                HashSet<int> ids = new HashSet<int>();

                foreach (TaskItem task in tasks)
                {
                    if (task == null || task.Id <= 0 || !ids.Add(task.Id))
                        throw new JsonSerializationException("Invalid or duplicate task ID.");
                }

                return tasks;
            }
            catch (Exception ex) when (
                ex is JsonException ||
                ex is ArgumentException ||
                ex is FormatException ||
                ex is InvalidCastException ||
                ex is OverflowException)
            {
                // Backup damaged JSON
                string backup;

                try
                {
                    backup = BackUpDamagedFile();
                }
                catch (IOException)
                {
                    throw new InvalidDataException(
                        "Invalid JSON. Backup failed.", ex);
                }
                catch (UnauthorizedAccessException)
                {
                    throw new InvalidDataException(
                        "Invalid JSON. No permission for backup.", ex);
                }

                throw new InvalidDataException(
                    "Invalid JSON. Backup saved: " + backup, ex);
            }
        }

        // Create backup of damaged JSON
        public string BackUpDamagedFile()
        {
            if (!File.Exists(filePath))
                return null;

            string backup = "tasks.damaged."
                + DateTime.Now.ToString("yyyyMMdd_HHmmssfff") + ".json";

            File.Copy(filePath, backup, false);
            return backup;
        }
    }

    // Converts FeatureTask and BugTask to JSON
    public class TaskItemConverter : JsonConverter
    {
        public override bool CanConvert(Type type)
        {
            return typeof(TaskItem).IsAssignableFrom(type);
        }

        // Save task information
        public override void WriteJson(
            JsonWriter writer, object value, JsonSerializer serializer)
        {
            TaskItem task = (TaskItem)value;

            JObject json = new JObject
            {
                ["Type"] = task.TypeName,
                ["Id"] = task.Id,
                ["Title"] = task.Title,
                ["Description"] = task.Description,
                ["Assignee"] = task.Assignee,
                ["DueDate"] = task.DueDate,
                ["Priority"] = task.Priority.ToString(),
                ["Status"] = task.Status.ToString()
            };

            json.WriteTo(writer);
        }

        // Load the correct task type
        public override object ReadJson(
            JsonReader reader, Type type,
            object existingValue, JsonSerializer serializer)
        {
            JObject json = JObject.Load(reader);

            // Read task details
            string taskType = (string)json["Type"];
            int id = (int)json["Id"];
            string title = (string)json["Title"];
            string description = (string)json["Description"];
            string assignee = (string)json["Assignee"];
            DateTime dueDate = (DateTime)json["DueDate"];

            // Check priority
            if (!Enum.TryParse((string)json["Priority"], true,
                out Priority priority) ||
                !Enum.IsDefined(typeof(Priority), priority))
                throw new JsonSerializationException("Invalid priority.");

            // Check status
            if (!Enum.TryParse((string)json["Status"], true,
                out WorkStatus status) ||
                !Enum.IsDefined(typeof(WorkStatus), status))
                throw new JsonSerializationException("Invalid status.");

            // Create FeatureTask or BugTask
            TaskItem task;

            if (taskType == "Feature")
                task = new FeatureTask(
                    id, title, description, assignee, dueDate, priority);
            else if (taskType == "Bug")
                task = new BugTask(
                    id, title, description, assignee, dueDate, priority);
            else
                throw new JsonSerializationException("Invalid task type.");

            // Restore task status
            task.ChangeStatus(status);

            return task;
        }
    }
}
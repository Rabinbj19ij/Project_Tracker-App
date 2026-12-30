
using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Project_Tracker_App
{
    // Handles saving and loading tasks using a JSON file.
    public class JsonTaskRepository : ITaskRepository
    {
        private readonly string filePath = "tasks.json";

        // Saves all tasks into the JSON file.
        public void Save(List<TaskItem> tasks)
        {
            string json = JsonConvert.SerializeObject(
                tasks,
                Formatting.Indented,
                new JsonSerializerSettings
                {
                    Converters = { new TaskItemConverter() }
                });

            File.WriteAllText(filePath, json);
        }

        // Loads tasks from the JSON file.
        public List<TaskItem> Load()
        {
            if (!File.Exists(filePath))
            {
                return new List<TaskItem>();
            }

            try
            {
                string json = File.ReadAllText(filePath);

                return JsonConvert.DeserializeObject<List<TaskItem>>(
                    json,
                    new JsonSerializerSettings
                    {
                        Converters = { new TaskItemConverter() }
                    }) ?? new List<TaskItem>();
            }
            catch (JsonException ex)
            {
                string backupPath = BackUpDamagedFile();

                throw new InvalidDataException(
                    "The JSON file is damaged. Backup created at: "
                    + backupPath, ex);
            }
        }

        // Creates a backup of the damaged JSON file.
        public string BackUpDamagedFile()
        {
            if (!File.Exists(filePath))
            {
                return null;
            }

            string backupPath = "tasks.damaged."
                + DateTime.Now.ToString("yyyyMMdd_HHmmssfff")
                + ".json";

            File.Copy(filePath, backupPath, false);

            return backupPath;
        }
    }

    // Handles converting TaskItem objects to and from JSON.
    // This preserves whether a task is a FeatureTask or BugTask.
    public class TaskItemConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return typeof(TaskItem).IsAssignableFrom(objectType);
        }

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

        public override object ReadJson(
            JsonReader reader,
            Type objectType,
            object existingValue,
            JsonSerializer serializer)
        {
            JObject json = JObject.Load(reader);

            string type = (string)json["Type"];
            int id = (int)json["Id"];
            string title = (string)json["Title"];
            string description = (string)json["Description"];
            string assignee = (string)json["Assignee"];
            DateTime dueDate = (DateTime)json["DueDate"];

            Priority priority = (Priority)Enum.Parse(
                typeof(Priority),
                (string)json["Priority"]);

            WorkStatus status = (WorkStatus)Enum.Parse(
                typeof(WorkStatus),
                (string)json["Status"]);

            TaskItem task;

            if (type == "Feature")
            {
                task = new FeatureTask(
                    id, title, description, assignee, dueDate, priority);
            }
            else if (type == "Bug")
            {
                task = new BugTask(
                    id, title, description, assignee, dueDate, priority);
            }
            else
            {
                throw new JsonSerializationException(
                    "Unknown task type: " + type);
            }

            task.ChangeStatus(status);

            return task;
        }
    }
}

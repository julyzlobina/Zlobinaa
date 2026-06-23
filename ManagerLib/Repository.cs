using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Newtonsoft.Json;

namespace ManagerLib
{
    public class Repository : IRepository
    {
        private List<TaskItem> _tasks;
        private int _nextId;

        public Repository()
        {
            _tasks = new List<TaskItem>();
            _nextId = 1;
        }

        public void Add(TaskItem task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            task.Id = GetNextId();
            _tasks.Add(task);
        }

        public void Update(TaskItem task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            var existing = GetById(task.Id);
            if (existing == null)
                throw new KeyNotFoundException($"Задача с ID {task.Id} не найдена");

            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.Priority = task.Priority;
            existing.DueDate = task.DueDate;
            existing.Status = task.Status;
            existing.IsImportant = task.IsImportant;

            if (task.Status == TaskState.Completed && !existing.CompletedAt.HasValue)
                existing.CompletedAt = DateTime.Now;
            else if (task.Status != TaskState.Completed)
                existing.CompletedAt = null;
        }

        public void Delete(int id)
        {
            var task = GetById(id);
            if (task != null)
                _tasks.Remove(task);
        }

        public TaskItem GetById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public IEnumerable<TaskItem> GetAll()
        {
            return _tasks.OrderBy(t => t.DueDate).ToList();
        }

        public IEnumerable<TaskItem> GetByStatus(TaskState status)
        {
            return _tasks.Where(t => t.Status == status);
        }

        public IEnumerable<TaskItem> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return GetAll();

            string lowerQuery = query.ToLowerInvariant();
            return _tasks.Where(t =>
                t.Title.ToLowerInvariant().Contains(lowerQuery) ||
                (t.Description != null && t.Description.ToLowerInvariant().Contains(lowerQuery)));
        }

        public void SaveToFile(string filePath)
        {
            var settings = new JsonSerializerSettings
            {
                Formatting = Newtonsoft.Json.Formatting.Indented,
                TypeNameHandling = TypeNameHandling.Auto
            };
            var json = JsonConvert.SerializeObject(_tasks, settings);
            File.WriteAllText(filePath, json);
        }

        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                return;

            var settings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Auto
            };
            var json = File.ReadAllText(filePath);
            _tasks = JsonConvert.DeserializeObject<List<TaskItem>>(json, settings) ?? new List<TaskItem>();
            _nextId = _tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1;
        }

        public int GetNextId()
        {
            return _nextId++;
        }
    }
}
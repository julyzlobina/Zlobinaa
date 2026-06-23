using System.Collections.Generic;

namespace ManagerLib
{
    public interface IRepository
    {
        void Add(TaskItem task);
        void Update(TaskItem task);
        void Delete(int id);
        TaskItem GetById(int id);
        IEnumerable<TaskItem> GetAll();
        IEnumerable<TaskItem> GetByStatus(TaskState status);
        IEnumerable<TaskItem> Search(string query);
        void SaveToFile(string filePath);
        void LoadFromFile(string filePath);
        int GetNextId();
    }
}
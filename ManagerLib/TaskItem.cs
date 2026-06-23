using System;
using System.Threading.Tasks;

namespace ManagerLib
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public TaskPriority Priority { get; set; }
        public DateTime DueDate { get; set; }
        public TaskState Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public bool IsImportant { get; set; }

        public TaskItem()
        {
            CreatedAt = DateTime.Now;
            Status = TaskState.New;
            Title = string.Empty;
            Description = string.Empty;
            IsImportant = false;
        }

        public TaskItem(string title, string description, TaskPriority priority, DateTime dueDate)
            : this()
        {
            Title = title ?? string.Empty;
            Description = description ?? string.Empty;
            Priority = priority;
            DueDate = dueDate;
        }

        public bool IsOverdue()
        {
            return Status != TaskState.Completed && DueDate < DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Title} ({(Status == TaskState.Completed ? "+" : "")})";
        }
    }
}
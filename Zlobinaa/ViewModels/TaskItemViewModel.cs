using ManagerLib;
using System;
using System.Threading.Tasks;

namespace Zlobinaa.ViewModels
{
    public class TaskItemViewModel : ViewModelBase
    {
        private readonly TaskItem _task;

        public TaskItemViewModel(TaskItem task)
        {
            _task = task ?? throw new ArgumentNullException(nameof(task));
        }

        public int Id => _task.Id;
        public string Title => _task.Title ?? string.Empty;
        public string Description => _task.Description ?? string.Empty;
        public TaskPriority Priority => _task.Priority;
        public DateTime DueDate => _task.DueDate;
        public TaskState Status => _task.Status;
        public bool IsImportant => _task.IsImportant;
        public bool IsOverdue => _task.IsOverdue();
        public DateTime? CompletedAt => _task.CompletedAt;

        public string StatusDisplay
        {
            get
            {
                switch (Status)
                {
                    case TaskState.New:
                        return "Новая";
                    case TaskState.InProgress:
                        return "В процессе";
                    case TaskState.Completed:
                        return "Завершена";
                    default:
                        return Status.ToString();
                }
            }
        }

        public string PriorityDisplay
        {
            get
            {
                switch (Priority)
                {
                    case TaskPriority.Low:
                        return "Низкий";
                    case TaskPriority.Medium:
                        return "Средний";
                    case TaskPriority.High:
                        return "Высокий";
                    case TaskPriority.Critical:
                        return "Критический";
                    default:
                        return Priority.ToString();
                }
            }
        }

        public string PriorityColor
        {
            get
            {
                switch (Priority)
                {
                    case TaskPriority.Low:
                        return "#cd5b80";
                    case TaskPriority.Medium:
                        return "#e85989";
                    case TaskPriority.High:
                        return "#fa5289";
                    case TaskPriority.Critical:
                        return "#ff0557";
                    default:
                        return "#000000";
                }
            }
        }

        public string OverdueDisplay => IsOverdue ? "Просрочено" : "В срок";
        public string DueDateDisplay => DueDate.ToString("dd.MM.yyyy");
        public string ImportantDisplay => IsImportant ? "⭐" : "";

        public TaskItem GetTaskItem() => _task;
    }
}
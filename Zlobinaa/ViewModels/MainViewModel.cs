using ManagerLib;
using Zlobinaa.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Zlobinaa.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly Repository _repository;
        private ObservableCollection<TaskItemViewModel> _allTasks;
        private ObservableCollection<TaskItemViewModel> _filteredTasks;
        private TaskItemViewModel _selectedTask;
        private string _searchQuery;
        private TaskState? _selectedStatus;
        private string _statusFilterText;

        // св-ва для добавления задачи
        private string _newTitle;
        private string _newDescription;
        private TaskPriority _newPriority;
        private DateTime _newDueDate;
        private TaskState _newStatus;
        private bool _newIsImportant;

        // св-ва для редактирования
        private bool _isEditing;
        private TaskItemViewModel _editingTask;
        private string _editingTitle;
        private string _editingDescription;
        private TaskPriority _editingPriority;
        private DateTime _editingDueDate;
        private TaskState _editingStatus;
        private bool _editingIsImportant;

        // св-ва для сортировки
        private string _currentSortMethod;

        // коллекции для комбобокс
        private ObservableCollection<TaskPriority> _priorityItems;
        private ObservableCollection<TaskState> _statusItems;
        private ObservableCollection<StatusFilterItem> _statusFilterItems;
        private StatusFilterItem _selectedStatusFilter;

        private ICommand _addTaskCommand;
        private ICommand _editTaskCommand;
        private ICommand _deleteTaskCommand;
        private ICommand _completeTaskCommand;
        private ICommand _saveTaskCommand;
        private ICommand _cancelEditCommand;
        private ICommand _refreshFilterCommand;
        private ICommand _toggleImportantCommand;
        private ICommand _sortByPriorityCommand;
        private ICommand _sortByDueDateCommand;
        private ICommand _sortByTitleCommand;
        private ICommand _resetSortCommand;

        public MainViewModel()
        {
            _repository = new Repository();
            _allTasks = new ObservableCollection<TaskItemViewModel>();
            _filteredTasks = new ObservableCollection<TaskItemViewModel>();
            _newDueDate = DateTime.Now.AddDays(7);
            _editingDueDate = DateTime.Now.AddDays(7);
            _newPriority = TaskPriority.Medium;
            _newStatus = TaskState.New;
            _currentSortMethod = "none";

            PriorityItems = new ObservableCollection<TaskPriority>(
                Enum.GetValues(typeof(TaskPriority)).Cast<TaskPriority>()
            );

            StatusItems = new ObservableCollection<TaskState>(
                Enum.GetValues(typeof(TaskState)).Cast<TaskState>()
            );

            StatusFilterItems = new ObservableCollection<StatusFilterItem>
            {
                new StatusFilterItem { DisplayName = "Все задачи", Value = null },
                new StatusFilterItem { DisplayName = "Новые", Value = TaskState.New },
                new StatusFilterItem { DisplayName = "В процессе", Value = TaskState.InProgress },
                new StatusFilterItem { DisplayName = "Завершены", Value = TaskState.Completed }
            };
            SelectedStatusFilter = StatusFilterItems.First();

            _addTaskCommand = new RelayCommand(ExecuteAddTask, CanExecuteAddTask);
            _editTaskCommand = new RelayCommand(ExecuteEditTask, CanExecuteEditTask);
            _deleteTaskCommand = new RelayCommand(ExecuteDeleteTask, CanExecuteDeleteTask);
            _completeTaskCommand = new RelayCommand(ExecuteCompleteTask, CanExecuteCompleteTask);
            _saveTaskCommand = new RelayCommand(ExecuteSaveTask, CanExecuteSaveTask);
            _cancelEditCommand = new RelayCommand(ExecuteCancelEdit);
            _refreshFilterCommand = new RelayCommand(ExecuteRefreshFilter);
            _toggleImportantCommand = new RelayCommand(ExecuteToggleImportant, CanExecuteToggleImportant);

            _sortByPriorityCommand = new RelayCommand(ExecuteSortByPriority);
            _sortByDueDateCommand = new RelayCommand(ExecuteSortByDueDate);
            _sortByTitleCommand = new RelayCommand(ExecuteSortByTitle);
            _resetSortCommand = new RelayCommand(ExecuteResetSort);

            // тестовые данные
            LoadSampleData();
            ApplyFilters();
        }

        // коллекции для комбобокс
        public ObservableCollection<TaskPriority> PriorityItems
        {
            get => _priorityItems;
            set => SetProperty(ref _priorityItems, value);
        }

        public ObservableCollection<TaskState> StatusItems
        {
            get => _statusItems;
            set => SetProperty(ref _statusItems, value);
        }

        public ObservableCollection<StatusFilterItem> StatusFilterItems
        {
            get => _statusFilterItems;
            set => SetProperty(ref _statusFilterItems, value);
        }

        public StatusFilterItem SelectedStatusFilter
        {
            get => _selectedStatusFilter;
            set
            {
                SetProperty(ref _selectedStatusFilter, value);
                SelectedStatus = value?.Value;
                ApplyFilters();
            }
        }

        // ссновные св-ва
        public ObservableCollection<TaskItemViewModel> Tasks
        {
            get => _filteredTasks;
            set => SetProperty(ref _filteredTasks, value);
        }

        public TaskItemViewModel SelectedTask
        {
            get => _selectedTask;
            set
            {
                SetProperty(ref _selectedTask, value);
                ((RelayCommand)_editTaskCommand)?.RaiseCanExecuteChanged();
                ((RelayCommand)_deleteTaskCommand)?.RaiseCanExecuteChanged();
                ((RelayCommand)_completeTaskCommand)?.RaiseCanExecuteChanged();
                ((RelayCommand)_toggleImportantCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                SetProperty(ref _searchQuery, value);
                ApplyFilters();
            }
        }

        public TaskState? SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                SetProperty(ref _selectedStatus, value);
                UpdateStatusFilterText();
            }
        }

        public string StatusFilterText
        {
            get => _statusFilterText;
            set => SetProperty(ref _statusFilterText, value);
        }

        // св-ва для добавления задачи
        public string NewTitle
        {
            get => _newTitle;
            set
            {
                SetProperty(ref _newTitle, value);
                ((RelayCommand)_addTaskCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string NewDescription
        {
            get => _newDescription;
            set => SetProperty(ref _newDescription, value);
        }

        public TaskPriority NewPriority
        {
            get => _newPriority;
            set => SetProperty(ref _newPriority, value);
        }

        public DateTime NewDueDate
        {
            get => _newDueDate;
            set => SetProperty(ref _newDueDate, value);
        }

        public TaskState NewStatus
        {
            get => _newStatus;
            set => SetProperty(ref _newStatus, value);
        }

        public bool NewIsImportant
        {
            get => _newIsImportant;
            set => SetProperty(ref _newIsImportant, value);
        }

        // св-ва для редактирования
        public bool IsEditing
        {
            get => _isEditing;
            set
            {
                SetProperty(ref _isEditing, value);
                ((RelayCommand)_saveTaskCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string EditingTitle
        {
            get => _editingTitle;
            set
            {
                SetProperty(ref _editingTitle, value);
                ((RelayCommand)_saveTaskCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string EditingDescription
        {
            get => _editingDescription;
            set => SetProperty(ref _editingDescription, value);
        }

        public TaskPriority EditingPriority
        {
            get => _editingPriority;
            set => SetProperty(ref _editingPriority, value);
        }

        public DateTime EditingDueDate
        {
            get => _editingDueDate;
            set
            {
                SetProperty(ref _editingDueDate, value);
                ((RelayCommand)_saveTaskCommand)?.RaiseCanExecuteChanged();
            }
        }

        public TaskState EditingStatus
        {
            get => _editingStatus;
            set => SetProperty(ref _editingStatus, value);
        }

        public bool EditingIsImportant
        {
            get => _editingIsImportant;
            set => SetProperty(ref _editingIsImportant, value);
        }

        // статистика
        public int TotalTasks => _allTasks.Count;
        public int CompletedTasks => _allTasks.Count(t => t.Status == TaskState.Completed);
        public int OverdueTasks => _allTasks.Count(t => t.IsOverdue);
        public int InProgressTasks => _allTasks.Count(t => t.Status == TaskState.InProgress);
        public int NewTasks => _allTasks.Count(t => t.Status == TaskState.New);

        public string StatisticsText =>
            $"Всего: {TotalTasks} | Новые: {NewTasks} | В процессе: {InProgressTasks} | Завершены: {CompletedTasks} | Просрочены: {OverdueTasks}";

        // команды - публичные св-ва
        public ICommand AddTaskCommand => _addTaskCommand;
        public ICommand EditTaskCommand => _editTaskCommand;
        public ICommand DeleteTaskCommand => _deleteTaskCommand;
        public ICommand CompleteTaskCommand => _completeTaskCommand;
        public ICommand SaveTaskCommand => _saveTaskCommand;
        public ICommand CancelEditCommand => _cancelEditCommand;
        public ICommand RefreshFilterCommand => _refreshFilterCommand;
        public ICommand ToggleImportantCommand => _toggleImportantCommand;
        public ICommand SortByPriorityCommand => _sortByPriorityCommand;
        public ICommand SortByDueDateCommand => _sortByDueDateCommand;
        public ICommand SortByTitleCommand => _sortByTitleCommand;
        public ICommand ResetSortCommand => _resetSortCommand;

        // методы загрузки данных
        private void LoadSampleData()
        {
            var task1 = new TaskItem("Важная задача", "пример", TaskPriority.High, DateTime.Now.AddDays(2));
            task1.IsImportant = true;
            _repository.Add(task1);

            var task2 = new TaskItem("Просроченная задача", "пример", TaskPriority.Critical, DateTime.Now.AddDays(-1));
            task2.IsImportant = true;
            _repository.Add(task2);

            var task3 = new TaskItem("Завершённая задача", "пример", TaskPriority.Medium, DateTime.Now.AddDays(-3));
            task3.Status = TaskState.Completed;
            task3.CompletedAt = DateTime.Now.AddDays(-2);
            _repository.Add(task3);

            LoadTasks();
        }

        private void LoadTasks()
        {
            try
            {
                var tasks = _repository.GetAll();
                _allTasks.Clear();
                foreach (var task in tasks)
                {
                    _allTasks.Add(new TaskItemViewModel(task));
                }
                OnPropertyChanged(nameof(StatisticsText));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке задач: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // фильтрация и сортировка
        private void ApplyFilters()
        {
            var filtered = _allTasks.AsEnumerable();

            if (_selectedStatus.HasValue)
            {
                filtered = filtered.Where(t => t.Status == _selectedStatus.Value);
            }

            if (!string.IsNullOrWhiteSpace(_searchQuery))
            {
                filtered = filtered.Where(t =>
                    t.Title.IndexOf(_searchQuery, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (t.Description != null && t.Description.IndexOf(_searchQuery, StringComparison.OrdinalIgnoreCase) >= 0)
                );
            }

            filtered = ApplySorting(filtered);

            Tasks.Clear();
            foreach (var task in filtered)
            {
                Tasks.Add(task);
            }
            OnPropertyChanged(nameof(StatisticsText));
        }

        private IEnumerable<TaskItemViewModel> ApplySorting(IEnumerable<TaskItemViewModel> items)
        {
            switch (_currentSortMethod)
            {
                case "priority":
                    return items.OrderByDescending(t => t.Priority).ThenBy(t => t.DueDate);
                case "duedate":
                    return items.OrderBy(t => t.DueDate);
                case "title":
                    return items.OrderBy(t => t.Title);
                default:
                    return items.OrderBy(t => t.DueDate);
            }
        }

        private void UpdateStatusFilterText()
        {
            StatusFilterText = _selectedStatus.HasValue ?
                $"Фильтр: {GetStatusDisplayName(_selectedStatus.Value)}" :
                "Все задачи";
        }

        private string GetStatusDisplayName(TaskState status)
        {
            switch (status)
            {
                case TaskState.New:
                    return "Новые";
                case TaskState.InProgress:
                    return "В процессе";
                case TaskState.Completed:
                    return "Завершены";
                default:
                    return status.ToString();
            }
        }

        //добавление 
        private bool CanExecuteAddTask()
        {
            return !string.IsNullOrWhiteSpace(NewTitle) && NewDueDate >= DateTime.Today;
        }

        private void ExecuteAddTask()
        {
            try
            {
                var task = new TaskItem(NewTitle, NewDescription, NewPriority, NewDueDate)
                {
                    Status = NewStatus,
                    IsImportant = NewIsImportant
                };

                _repository.Add(task);
                _allTasks.Add(new TaskItemViewModel(task));

                NewTitle = string.Empty;
                NewDescription = string.Empty;
                NewPriority = TaskPriority.Low;
                NewStatus = TaskState.New;
                NewDueDate = DateTime.Now.AddDays(7);
                NewIsImportant = false;

                ApplyFilters();
                MessageBox.Show("Задача добавлена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении задачи: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // редактирование
        private bool CanExecuteEditTask()
        {
            return SelectedTask != null && !_isEditing;
        }

        private void ExecuteEditTask()
        {
            if (SelectedTask != null)
            {
                StartEditing(SelectedTask);
            }
        }

        private void StartEditing(TaskItemViewModel task)
        {
            IsEditing = true;
            _editingTask = task;
            EditingTitle = task.Title;
            EditingDescription = task.Description;
            EditingPriority = task.Priority;
            EditingDueDate = task.DueDate;
            EditingStatus = task.Status;
            EditingIsImportant = task.IsImportant;

            ((RelayCommand)_saveTaskCommand)?.RaiseCanExecuteChanged();
        }

        // удаление
        private bool CanExecuteDeleteTask()
        {
            return SelectedTask != null;
        }

        private void ExecuteDeleteTask()
        {
            if (SelectedTask == null) return;

            var result = MessageBox.Show($"Удалить задачу \"{SelectedTask.Title}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var taskId = SelectedTask.Id;
                    _repository.Delete(taskId);

                    var taskToRemove = SelectedTask;
                    _allTasks.Remove(taskToRemove);
                    Tasks.Remove(taskToRemove);

                    if (_isEditing && _editingTask == taskToRemove)
                    {
                        IsEditing = false;
                        _editingTask = null;
                        ((RelayCommand)_saveTaskCommand)?.RaiseCanExecuteChanged();
                    }

                    OnPropertyChanged(nameof(StatisticsText));
                    MessageBox.Show("Задача удалена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении задачи: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // завершение
        private bool CanExecuteCompleteTask()
        {
            return SelectedTask != null && SelectedTask.Status != TaskState.Completed;
        }

        private void ExecuteCompleteTask()
        {
            if (SelectedTask == null) return;

            try
            {
                var task = SelectedTask.GetTaskItem();
                task.Status = TaskState.Completed;
                _repository.Update(task);

                var updatedViewModel = new TaskItemViewModel(task);
                var index = _allTasks.IndexOf(SelectedTask);
                if (index >= 0)
                {
                    _allTasks[index] = updatedViewModel;
                }

                ApplyFilters();
                OnPropertyChanged(nameof(StatisticsText));
                MessageBox.Show($"Задача \"{task.Title}\" завершена.", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при завершении задачи: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // сохранение / отмена редактирования
        private bool CanExecuteSaveTask()
        {
            return IsEditing &&
                   !string.IsNullOrWhiteSpace(EditingTitle) &&
                   EditingDueDate >= DateTime.Today;
        }

        private void ExecuteSaveTask()
        {
            try
            {
                var task = _editingTask.GetTaskItem();
                task.Title = EditingTitle;
                task.Description = EditingDescription;
                task.Priority = EditingPriority;
                task.DueDate = EditingDueDate;
                task.Status = EditingStatus;
                task.IsImportant = EditingIsImportant;

                _repository.Update(task);

                var updatedViewModel = new TaskItemViewModel(task);
                var index = _allTasks.IndexOf(_editingTask);
                if (index >= 0)
                {
                    _allTasks[index] = updatedViewModel;
                }

                IsEditing = false;
                _editingTask = null;
                ApplyFilters();
                OnPropertyChanged(nameof(StatisticsText));

                ((RelayCommand)_saveTaskCommand)?.RaiseCanExecuteChanged();
                ((RelayCommand)_editTaskCommand)?.RaiseCanExecuteChanged();

                MessageBox.Show("Задача обновлена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении задачи: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteCancelEdit()
        {
            IsEditing = false;
            _editingTask = null;
            ((RelayCommand)_saveTaskCommand)?.RaiseCanExecuteChanged();
        }

        private void ExecuteRefreshFilter()
        {
            SelectedStatus = null;
            SearchQuery = string.Empty;
            SelectedStatusFilter = StatusFilterItems.First();
            ApplyFilters();
        }

        private void ExecuteSortByPriority()
        {
            _currentSortMethod = "priority";
            ApplyFilters();
            //MessageBox.Show("Сортировка по приоритету применена!", "Информация",
                //MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExecuteSortByDueDate()
        {
            _currentSortMethod = "duedate";
            ApplyFilters();
            //MessageBox.Show("Сортировка по сроку выполнения применена!", "Информация",
                //MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExecuteSortByTitle()
        {
            _currentSortMethod = "title";
            ApplyFilters();
            //MessageBox.Show("Сортировка по названию применена!", "Информация",
                //MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExecuteResetSort()
        {
            _currentSortMethod = "none";
            ApplyFilters();
            //MessageBox.Show("Сортировка сброшена!", "Информация",
                //MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // важность
        private bool CanExecuteToggleImportant()
        {
            return SelectedTask != null;
        }

        private void ExecuteToggleImportant()
        {
            if (SelectedTask == null) return;

            try
            {
                var task = SelectedTask.GetTaskItem();
                task.IsImportant = !task.IsImportant;
                _repository.Update(task);

                var updatedViewModel = new TaskItemViewModel(task);
                var index = _allTasks.IndexOf(SelectedTask);
                if (index >= 0)
                {
                    _allTasks[index] = updatedViewModel;
                }

                ApplyFilters();
                OnPropertyChanged(nameof(StatisticsText));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при изменении важности: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // сохранение и загрузка
        public void SaveTasksToFile(string filePath)
        {
            try
            {
                var tasks = _allTasks.Select(vm => vm.GetTaskItem()).ToList();
                var tempRepository = new Repository();
                foreach (var task in tasks)
                {
                    tempRepository.Add(task);
                }
                tempRepository.SaveToFile(filePath);
                MessageBox.Show($"Задачи сохранены в файл: {filePath}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void LoadTasksFromFile(string filePath)
        {
            try
            {
                _repository.LoadFromFile(filePath);
                LoadTasks();
                ApplyFilters();
                OnPropertyChanged(nameof(StatisticsText));
                MessageBox.Show($"Задачи загружены из файла: {filePath}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // фильтрация по статусу
        public class StatusFilterItem
        {
            public string DisplayName { get; set; }
            public TaskState? Value { get; set; }

            public override string ToString()
            {
                return DisplayName;
            }
        }
    }
}
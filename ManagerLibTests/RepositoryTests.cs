using Microsoft.VisualStudio.TestTools.UnitTesting;
using ManagerLib;
using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;

namespace ManagerLibTests
{
    [TestClass]
    public class RepositoryTests
    {
        private Repository _repository;

        [TestInitialize]
        public void Setup()
        {
            _repository = new Repository();
        }

        [TestMethod]
        public void Add_ValidTask_AddsSuccessfully()
        {
            // Arrange
            var task = new TaskItem("Test Task", "Description", TaskPriority.Medium, DateTime.Now.AddDays(5));

            // Act
            _repository.Add(task);
            var tasks = _repository.GetAll();

            // Assert
            Assert.AreEqual(1, tasks.Count());
            Assert.IsTrue(task.Id > 0);
        }

        [TestMethod]
        public void Add_NullTask_ThrowsArgumentNullException()
        {
            try
            {
                _repository.Add(null);
                Assert.Fail("Ожидалось исключение ArgumentNullException, но оно не было выброшено");
            }
            catch (ArgumentNullException)
            {
                // исключение перехвачено - тест пройден
            }
            catch (Exception ex)
            {
                Assert.Fail($"Ожидалось ArgumentNullException, но было выброшено: {ex.GetType().Name}");
            }
        }

        [TestMethod]
        public void Update_ExistingTask_UpdatesSuccessfully()
        {
            // Arrange
            var task = new TaskItem("Original Title", "Description", TaskPriority.Medium, DateTime.Now.AddDays(5));
            _repository.Add(task);

            // Act
            task.Title = "Updated Title";
            task.Description = "Updated Description";
            task.Priority = TaskPriority.High;
            _repository.Update(task);

            // Assert
            var updated = _repository.GetById(task.Id);
            Assert.AreEqual("Updated Title", updated.Title);
            Assert.AreEqual("Updated Description", updated.Description);
            Assert.AreEqual(TaskPriority.High, updated.Priority);
        }

        [TestMethod]
        public void Update_NonExistingTask_ThrowsKeyNotFoundException()
        {
            var task = new TaskItem("Test", "Desc", TaskPriority.Low, DateTime.Now);
            task.Id = 999;

            try
            {
                _repository.Update(task);
                Assert.Fail("Ожидалось исключение KeyNotFoundException, но оно не было выброшено");
            }
            catch (KeyNotFoundException)
            {
                // исключение перехвачено - тест пройден
            }
            catch (Exception ex)
            {
                Assert.Fail($"Ожидалось KeyNotFoundException, но было выброшено: {ex.GetType().Name}");
            }
        }

        [TestMethod]
        public void Delete_ExistingTask_RemovesSuccessfully()
        {
            // Arrange
            var task = new TaskItem("Test Task", "Description", TaskPriority.Medium, DateTime.Now.AddDays(5));
            _repository.Add(task);

            // Act
            _repository.Delete(task.Id);
            var tasks = _repository.GetAll();

            // Assert
            Assert.AreEqual(0, tasks.Count());
        }

        [TestMethod]
        public void Delete_NonExistingTask_DoesNothing()
        {
            // Arrange
            var task = new TaskItem("Test Task", "Description", TaskPriority.Medium, DateTime.Now.AddDays(5));
            _repository.Add(task);
            var countBefore = _repository.GetAll().Count();

            // Act
            _repository.Delete(999);

            // Assert
            Assert.AreEqual(countBefore, _repository.GetAll().Count());
        }

        [TestMethod]
        public void GetByStatus_ReturnsCorrectTasks()
        {
            // Arrange
            var task1 = new TaskItem("Task 1", "Desc", TaskPriority.Low, DateTime.Now);
            var task2 = new TaskItem("Task 2", "Desc", TaskPriority.Medium, DateTime.Now);
            task2.Status = TaskState.InProgress;
            var task3 = new TaskItem("Task 3", "Desc", TaskPriority.High, DateTime.Now);
            task3.Status = TaskState.Completed;

            _repository.Add(task1);
            _repository.Add(task2);
            _repository.Add(task3);

            // Act
            var newTasks = _repository.GetByStatus(TaskState.New);
            var inProgressTasks = _repository.GetByStatus(TaskState.InProgress);
            var completedTasks = _repository.GetByStatus(TaskState.Completed);

            // Assert
            Assert.AreEqual(1, newTasks.Count());
            Assert.AreEqual(1, inProgressTasks.Count());
            Assert.AreEqual(1, completedTasks.Count());
        }

        [TestMethod]
        public void Search_ReturnsCorrectTasks()
        {
            // Arrange
            var task1 = new TaskItem("Important Task", "Contains keyword", TaskPriority.High, DateTime.Now);
            var task2 = new TaskItem("Regular Task", "Description with keyword", TaskPriority.Medium, DateTime.Now);
            var task3 = new TaskItem("Different", "No match here", TaskPriority.Low, DateTime.Now);

            _repository.Add(task1);
            _repository.Add(task2);
            _repository.Add(task3);

            // Act
            var results = _repository.Search("keyword");

            // Assert
            Assert.AreEqual(2, results.Count());
        }

        [TestMethod]
        public void Search_EmptyQuery_ReturnsAllTasks()
        {
            // Arrange
            var task1 = new TaskItem("Task 1", "Desc 1", TaskPriority.Low, DateTime.Now);
            var task2 = new TaskItem("Task 2", "Desc 2", TaskPriority.Medium, DateTime.Now);
            _repository.Add(task1);
            _repository.Add(task2);

            // Act
            var results = _repository.Search("");

            // Assert
            Assert.AreEqual(2, results.Count());
        }

        [TestMethod]
        public void Search_CaseInsensitive_ReturnsCorrectTasks()
        {
            // Arrange
            var task1 = new TaskItem("Important Task", "Contains KEYWORD", TaskPriority.High, DateTime.Now);
            var task2 = new TaskItem("Regular Task", "Description with keyword", TaskPriority.Medium, DateTime.Now);

            _repository.Add(task1);
            _repository.Add(task2);

            // Act
            var results = _repository.Search("keyword");

            // Assert
            Assert.AreEqual(2, results.Count());
        }

        [TestMethod]
        public void SaveAndLoadFromFile_WorksCorrectly()
        {
            // Arrange
            var tempFile = Path.GetTempFileName();
            var task1 = new TaskItem("Task 1", "Desc 1", TaskPriority.High, DateTime.Now.AddDays(3));
            var task2 = new TaskItem("Task 2", "Desc 2", TaskPriority.Medium, DateTime.Now.AddDays(7));
            _repository.Add(task1);
            _repository.Add(task2);
            _repository.SaveToFile(tempFile);

            // Act
            var newRepository = new Repository();
            newRepository.LoadFromFile(tempFile);
            var loadedTasks = newRepository.GetAll();

            // Assert
            Assert.AreEqual(2, loadedTasks.Count());
            var loadedTask1 = loadedTasks.First();
            Assert.AreEqual(task1.Title, loadedTask1.Title);
            Assert.AreEqual(task1.Description, loadedTask1.Description);
            Assert.AreEqual(task1.Priority, loadedTask1.Priority);

            // Cleanup
            File.Delete(tempFile);
        }

        [TestMethod]
        public void LoadFromFile_NonExistingFile_DoesNothing()
        {
            // Act
            _repository.LoadFromFile("non_existing_file.json");
            var tasks = _repository.GetAll();

            // Assert
            Assert.AreEqual(0, tasks.Count());
        }

        [TestMethod]
        public void GetNextId_ReturnsIncrementedValue()
        {
            // Arrange
            var task1 = new TaskItem("Task 1", "Desc", TaskPriority.Low, DateTime.Now);
            var task2 = new TaskItem("Task 2", "Desc", TaskPriority.Medium, DateTime.Now);
            _repository.Add(task1);
            _repository.Add(task2);

            // Act & Assert
            Assert.AreEqual(1, task1.Id);
            Assert.AreEqual(2, task2.Id);
            Assert.AreEqual(3, _repository.GetNextId());
        }

        [TestMethod]
        public void IsOverdue_ReturnsTrue_WhenTaskIsOverdue()
        {
            // Arrange
            var task = new TaskItem("Overdue Task", "Desc", TaskPriority.Medium, DateTime.Now.AddDays(-1));

            // Act & Assert
            Assert.IsTrue(task.IsOverdue());
        }

        [TestMethod]
        public void IsOverdue_ReturnsFalse_WhenTaskIsNotOverdue()
        {
            // Arrange
            var task = new TaskItem("Future Task", "Desc", TaskPriority.Medium, DateTime.Now.AddDays(1));

            // Act & Assert
            Assert.IsFalse(task.IsOverdue());
        }

        [TestMethod]
        public void IsOverdue_ReturnsFalse_WhenTaskIsCompleted()
        {
            // Arrange
            var task = new TaskItem("Completed Task", "Desc", TaskPriority.Medium, DateTime.Now.AddDays(-5));
            task.Status = TaskState.Completed;

            // Act & Assert
            Assert.IsFalse(task.IsOverdue());
        }

        [TestMethod]
        public void CompletedAt_IsSet_WhenTaskCompleted()
        {
            // Arrange
            var task = new TaskItem("Task", "Desc", TaskPriority.Medium, DateTime.Now);
            _repository.Add(task);

            // Act
            task.Status = TaskState.Completed;
            _repository.Update(task);

            // Assert
            Assert.IsNotNull(task.CompletedAt);
        }

        [TestMethod]
        public void CompletedAt_IsCleared_WhenTaskUncompleted()
        {
            // Arrange
            var task = new TaskItem("Task", "Desc", TaskPriority.Medium, DateTime.Now);
            _repository.Add(task);
            task.Status = TaskState.Completed;
            _repository.Update(task);
            Assert.IsNotNull(task.CompletedAt);

            // Act
            task.Status = TaskState.InProgress;
            _repository.Update(task);

            // Assert
            Assert.IsNull(task.CompletedAt);
        }

        [TestMethod]
        public void GetAll_ReturnsTasksOrderedByDueDate()
        {
            // Arrange
            var task1 = new TaskItem("Task 1", "Desc", TaskPriority.Low, DateTime.Now.AddDays(10));
            var task2 = new TaskItem("Task 2", "Desc", TaskPriority.Medium, DateTime.Now.AddDays(1));
            var task3 = new TaskItem("Task 3", "Desc", TaskPriority.High, DateTime.Now.AddDays(5));

            _repository.Add(task1);
            _repository.Add(task2);
            _repository.Add(task3);

            // Act
            var tasks = _repository.GetAll().ToList();

            // Assert
            Assert.AreEqual(task2.DueDate, tasks[0].DueDate);
            Assert.AreEqual(task3.DueDate, tasks[1].DueDate);
            Assert.AreEqual(task1.DueDate, tasks[2].DueDate);
        }

        [TestMethod]
        public void ToggleImportant_WorksCorrectly()
        {
            // Arrange
            var task = new TaskItem("Task", "Desc", TaskPriority.Medium, DateTime.Now);
            task.IsImportant = false;
            _repository.Add(task);

            // Act
            task.IsImportant = true;
            _repository.Update(task);

            // Assert
            var updated = _repository.GetById(task.Id);
            Assert.IsTrue(updated.IsImportant);

            // Act again
            task.IsImportant = false;
            _repository.Update(task);

            // Assert
            updated = _repository.GetById(task.Id);
            Assert.IsFalse(updated.IsImportant);
        }
    }
}
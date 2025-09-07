using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoMinimalAPI.Data;
using ToDoMinimalAPI.DTO;
using ToDoMinimalAPI.Models;
using ToDoMinimalAPI.Services;

namespace ToDoMinimalApi.Tests
{
    public class TodoServiceTests
    {
        private TodoService CreateService()
        {
            var context = TestDbContext.Create();

            var mapperMock = new Mock<IMapper>();
            mapperMock.Setup(m => m.Map<TodoItem>(It.IsAny<TodoCreateDto>()))
                      .Returns<TodoCreateDto>(dto => new TodoItem
                      {
                          Id = Guid.NewGuid(),
                          Title = dto.Title,
                          Description = dto.Description,
                          ExpiryDate = dto.ExpiryDate,
                          PercentComplete = 0,
                      });

            mapperMock.Setup(m => m.Map(It.IsAny<TodoUpdateDto>(), It.IsAny<TodoItem>()))
            .Callback<TodoUpdateDto, TodoItem>((dto, entity) =>
            {
                entity.Title = dto.Title;
                entity.Description = dto.Description;
                entity.ExpiryDate = dto.ExpiryDate;
            });

            return new TodoService(context, mapperMock.Object);
        }

        [Fact]
        public async Task GetAllTodosAsync_ShouldReturnAllTodos()
        {
            var service = CreateService();
            var todos = await service.GetAllTodosAsync();

            todos.Should().HaveCount(2);
            todos.Select(t => t.Title).Should().Contain(new[] { "Task Today", "Task Tomorrow" });
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnCorrectTodo()
        {
            var service = CreateService();
            var existingTodo = (await service.GetAllTodosAsync()).First();

            var todo = await service.GetByIdAsync(existingTodo.Id);

            todo.Should().NotBeNull();
            todo!.Title.Should().Be(existingTodo.Title);
        }

        [Fact]
        public async Task GetIncomingAsync_ShouldReturnCorrectTodos()
        {
            var service = CreateService();

            // Test Today
            var todayTodos = await service.GetIncomingAsync(TodoPeriod.Today);
            todayTodos.Should().OnlyContain(t => t.ExpiryDate == DateTime.UtcNow.Date);

            // Test NextDay
            var nextDayTodos = await service.GetIncomingAsync(TodoPeriod.NextDay);
            nextDayTodos.Should().OnlyContain(t => t.ExpiryDate == DateTime.UtcNow.Date.AddDays(1));

            // Test CurrentWeek
            var weekTodos = await service.GetIncomingAsync(TodoPeriod.CurrentWeek);
            var today = DateTime.UtcNow.Date;
            int diffToMonday = ((int)today.DayOfWeek + 6) % 7;
            var startOfWeek = today.AddDays(-diffToMonday);
            var endOfWeek = startOfWeek.AddDays(7);

            weekTodos.Should().OnlyContain(t => t.ExpiryDate >= startOfWeek && t.ExpiryDate < endOfWeek);
        }

        [Fact]
        public async Task CreateAsync_ShouldAddTodo()
        {
            var service = CreateService();

            var dto = new TodoCreateDto
            {
                Title = "New Task",
                Description = "New Description",
                ExpiryDate = DateTime.UtcNow.AddDays(2)
            };

            var created = await service.CreateAsync(dto);

            created.Should().NotBeNull();
            created.Title.Should().Be(dto.Title);

            var allTodos = await service.GetAllTodosAsync();
            allTodos.Should().ContainSingle(t => t.Id == created.Id);
        }

        [Fact]
        public async Task UpdateAsync_ShouldModifyExistingTodo()
        {
            var service = CreateService();
            var todo = (await service.GetAllTodosAsync()).First();

            var dto = new TodoUpdateDto
            {
                Id = todo.Id,
                Title = "Updated Task",
                Description = "Updated Desc",
                ExpiryDate = DateTime.UtcNow.AddDays(3)
            };

            var updated = await service.UpdateAsync(dto);
            updated.Should().NotBeNull();
            updated!.Title.Should().Be("Updated Task");
        }

        [Fact]
        public async Task DeleteAsync_ShouldRemoveTodo()
        {
            var service = CreateService();
            var todo = (await service.GetAllTodosAsync()).First();

            var result = await service.DeleteAsync(todo.Id);

            result.Should().BeTrue();
            var allTodos = await service.GetAllTodosAsync();
            allTodos.Should().NotContain(t => t.Id == todo.Id);
        }

        [Fact]
        public async Task SetPercentCompleteAsync_ShouldUpdatePercent()
        {
            var service = CreateService();
            var todo = (await service.GetAllTodosAsync()).First();

            var updated = await service.SetPercentCompleteAsync(todo.Id, 50);

            updated.Should().NotBeNull();
            updated!.PercentComplete.Should().Be(50);
        }

        [Fact]
        public async Task MarkAsDone_ShouldSetPercentCompleteTo100()
        {
            var service = CreateService();
            var todo = (await service.GetAllTodosAsync()).First();

            var updated = await service.MarkAsDone(todo.Id);

            updated.Should().NotBeNull();
            updated!.PercentComplete.Should().Be(100);
        }
    }
}

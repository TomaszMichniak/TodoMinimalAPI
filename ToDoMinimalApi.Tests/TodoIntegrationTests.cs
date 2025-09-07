using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using ToDoMinimalAPI.DTO;
using ToDoMinimalAPI.Models;

namespace ToDoMinimalApi.Tests
{
    public class TodoApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public TodoApiIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAllTodos_ShouldReturnOk()
        {
            var response = await _client.GetAsync("/todos/");
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task CreateTodo_ShouldReturnCreatedTodo()
        {
            var newTodo = new TodoCreateDto
            {
                Title = "Test Task",
                Description = "Test Description",
                ExpiryDate = DateTime.UtcNow.AddDays(1)
            };

            var response = await _client.PostAsJsonAsync("/todos/", newTodo);
            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var created = await response.Content.ReadFromJsonAsync<TodoItem>();
            created.Should().NotBeNull();
            created!.Title.Should().Be(newTodo.Title);
        }

        [Fact]
        public async Task GetTodoById_ShouldReturnTodo()
        {
            var newTodo = new TodoCreateDto
            {
                Title = "Test GetById",
                Description = "Desc",
                ExpiryDate = DateTime.UtcNow.AddDays(1)
            };

            var createResponse = await _client.PostAsJsonAsync("/todos/", newTodo);
            var created = await createResponse.Content.ReadFromJsonAsync<TodoItem>();

            var response = await _client.GetAsync($"/todos/{created!.Id}");
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var todo = await response.Content.ReadFromJsonAsync<TodoItem>();
            todo!.Id.Should().Be(created.Id);
        }

        [Fact]
        public async Task UpdateTodo_ShouldReturnUpdatedTodo()
        {
            var newTodo = new TodoCreateDto
            {
                Title = "To Update",
                Description = "Desc",
                ExpiryDate = DateTime.UtcNow.AddDays(2)
            };

            var createResponse = await _client.PostAsJsonAsync("/todos/", newTodo);
            var created = await createResponse.Content.ReadFromJsonAsync<TodoItem>();

            var updateDto = new TodoUpdateDto
            {
                Id = created!.Id,
                Title = "Updated",
                Description = "Updated Desc",
                ExpiryDate = DateTime.UtcNow.AddDays(3)
            };

            var response = await _client.PutAsJsonAsync("/todos/", updateDto);
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var updated = await response.Content.ReadFromJsonAsync<TodoItem>();
            updated!.Title.Should().Be("Updated");
        }

        [Fact]
        public async Task SetPercentComplete_ShouldReturnUpdatedTodo()
        {
            var newTodo = new TodoCreateDto
            {
                Title = "Percent Test",
                Description = "Desc",
                ExpiryDate = DateTime.UtcNow.AddDays(2)
            };

            var createResponse = await _client.PostAsJsonAsync("/todos/", newTodo);
            var created = await createResponse.Content.ReadFromJsonAsync<TodoItem>();

            var response = await _client.PatchAsync($"/todos/{created!.Id}/percent?percent=50", null);
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var updated = await response.Content.ReadFromJsonAsync<TodoItem>();
            updated!.PercentComplete.Should().Be(50);
        }

        [Fact]
        public async Task MarkAsDone_ShouldReturnDoneTodo()
        {
            var newTodo = new TodoCreateDto
            {
                Title = "Mark Done Test",
                Description = "Desc",
                ExpiryDate = DateTime.UtcNow.AddDays(2)
            };

            var createResponse = await _client.PostAsJsonAsync("/todos/", newTodo);
            var created = await createResponse.Content.ReadFromJsonAsync<TodoItem>();

            var response = await _client.PatchAsync($"/todos/{created!.Id}/markAsDone", null);
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var doneTodo = await response.Content.ReadFromJsonAsync<TodoItem>();
            doneTodo!.IsDone.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteTodo_ShouldReturnNoContent()
        {
            var newTodo = new TodoCreateDto
            {
                Title = "Delete Test",
                Description = "Desc",
                ExpiryDate = DateTime.UtcNow.AddDays(2)
            };

            var createResponse = await _client.PostAsJsonAsync("/todos/", newTodo);
            var created = await createResponse.Content.ReadFromJsonAsync<TodoItem>();

            var response = await _client.DeleteAsync($"/todos/{created!.Id}");
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }


        [Fact]
        public async Task CreateTodo_InvalidDto_ShouldReturnBadRequest()
        {
            var dto = new TodoCreateDto
            {
                Description="Description",
                ExpiryDate = DateTime.UtcNow.AddDays(1)
            };

            var response = await _client.PostAsJsonAsync("/todos", dto);

            Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreateTodo_ValidDto_ShouldReturnCreated()
        {
            var dto = new TodoCreateDto
            {
                Title = "Test Task",
                Description="Test",
                ExpiryDate = DateTime.UtcNow.AddDays(1),
                PercentComplete = 0
            };

            var response = await _client.PostAsJsonAsync("/todos", dto);

            Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);
        }
    }
}

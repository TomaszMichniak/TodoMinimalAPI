using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoMinimalAPI.Data;
using ToDoMinimalAPI.Models;

namespace ToDoMinimalApi.Tests
{
    public static class TestDbContext
    {
        public static TodoDbContext Create()
        {
            var options = new DbContextOptionsBuilder<TodoDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new TodoDbContext(options);

            context.Todos.AddRange(
                new TodoItem { Title = "Task Today",Description="Description", ExpiryDate = DateTime.UtcNow.Date },
                new TodoItem { Title = "Task Tomorrow",Description= "Description", ExpiryDate = DateTime.UtcNow.Date.AddDays(1) }
            );
            context.SaveChanges();

            return context;
        }
    }
}

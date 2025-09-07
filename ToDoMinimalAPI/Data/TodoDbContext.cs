using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ToDoMinimalAPI.Models;

namespace ToDoMinimalAPI.Data
{
    public class TodoDbContext : DbContext
    {
        public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options) { }

        public DbSet<TodoItem> Todos { get; set; }
    }
}

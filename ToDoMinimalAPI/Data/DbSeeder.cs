using Microsoft.EntityFrameworkCore;
using ToDoMinimalAPI.Models;

namespace ToDoMinimalAPI.Data
{
    public  class DbSeeder
    {
        private readonly TodoDbContext _dbContext;

        public DbSeeder(TodoDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public void Seed()
        {
            _dbContext.Database.EnsureCreated();

            if (_dbContext.Todos.Any()) return;

            var todos = new List<TodoItem>
        {
            new ()
            {
                Title = "Understand a colleague’s code",
                Description = "Try to figure out what they meant… or just pretend you know.",
                ExpiryDate = DateTime.UtcNow.AddDays(2),
                PercentComplete = 20
            },
            new ()
            {
                Title = "A pointless commit",
                Description = "Make a commit just so GitHub has something to show in your stats.",
                ExpiryDate = DateTime.UtcNow.AddDays(5),
                PercentComplete = 50
            },
            new ()
            {
                Title = "Unit tests",
                Description = "Write one test and pretend the whole project is covered.",
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                PercentComplete = 100
            }
        };

            _dbContext.Todos.AddRange(todos);
            _dbContext.SaveChanges();
        }
    }
}

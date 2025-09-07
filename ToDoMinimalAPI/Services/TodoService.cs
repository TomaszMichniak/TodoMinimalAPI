using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ToDoMinimalAPI.Data;
using ToDoMinimalAPI.DTO;
using ToDoMinimalAPI.Models;

namespace ToDoMinimalAPI.Services
{
    public class TodoService
    {
        private readonly TodoDbContext _dbContext;
        private readonly IMapper _mapper;

        public TodoService(TodoDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<List<TodoItem>> GetAllTodosAsync() =>
            await _dbContext.Todos.ToListAsync();

        public async Task<TodoItem?> GetByIdAsync(Guid id) =>
            await _dbContext.Todos.FindAsync(id);

        public async Task<List<TodoItem>?> GetIncomingAsync(TodoPeriod period)
        {
            var today = DateTime.UtcNow.Date; 
            DateTime rangeStart;
            DateTime rangeEnd;

            switch (period)
            {
                case TodoPeriod.Today:
                    rangeStart = today;
                    rangeEnd = today.AddDays(1);
                    break;

                case TodoPeriod.NextDay:
                    rangeStart = today.AddDays(1);
                    rangeEnd = rangeStart.AddDays(1);
                    break;

                case TodoPeriod.CurrentWeek:
                    int diffToMonday = ((int)today.DayOfWeek + 6) % 7;
                    rangeStart = today.AddDays(-diffToMonday);
                    rangeEnd = rangeStart.AddDays(7);
                    break;

                default:
                    return null;
            }

            return await _dbContext.Todos
                .Where(t => t.ExpiryDate >= rangeStart && t.ExpiryDate < rangeEnd)
                .ToListAsync();
        }

        public async Task<TodoItem> CreateAsync(TodoCreateDto todoDto)
        {
            var todo = _mapper.Map<TodoItem>(todoDto);
            _dbContext.Todos.Add(todo);
            await _dbContext.SaveChangesAsync();
            return todo;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var todo = await _dbContext.Todos.FindAsync(id);
            if (todo == null) return false;

            _dbContext.Todos.Remove(todo);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<TodoItem?> UpdateAsync(TodoUpdateDto updatedTodoDto)
        {
            var existingTodo = await _dbContext.Todos
                .FirstOrDefaultAsync(t => t.Id == updatedTodoDto.Id);

            if (existingTodo == null)
                return null; 

            _mapper.Map(updatedTodoDto, existingTodo);

            await _dbContext.SaveChangesAsync();
            return existingTodo;
        }


        public async Task<TodoItem?> SetPercentCompleteAsync(Guid id, int percent)
        {
            var todo = await _dbContext.Todos.FindAsync(id);
            if (todo == null) return null;

            todo.PercentComplete = percent;
            await   _dbContext.SaveChangesAsync();
            return todo;
        }
        public async Task<TodoItem?> MarkAsDone(Guid id)
        {
            var todo = await _dbContext.Todos.FindAsync(id);
            if (todo == null) return null;

            todo.PercentComplete = 100;
            await _dbContext.SaveChangesAsync();
            return todo;
        }

    }
}

namespace ToDoMinimalAPI.Models
{
    public class TodoItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime ExpiryDate { get; set; }
        public int PercentComplete { get; set; }
        public bool IsDone => PercentComplete >= 100;
    }
}

namespace ToDoApi.Models
{
    /// <summary>
    /// Model representing a ToDo item.
    /// </summary>
    public class TodoItem
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public bool IsComplete { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

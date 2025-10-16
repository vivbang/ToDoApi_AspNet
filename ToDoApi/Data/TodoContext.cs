using Microsoft.EntityFrameworkCore;                                
using ToDoApi.Models;

namespace ToDoApi.Data
{
    /// <summary>
    /// Database context for ToDo items.
    /// </summary>
    public class TodoContext : DbContext
    {
        public TodoContext(DbContextOptions<TodoContext> options)
            : base(options)
        {
        }
        public DbSet<TodoItem> TodoItems { get; set; } = null!;

    }
}

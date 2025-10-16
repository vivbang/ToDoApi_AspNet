using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ToDoApi.Data;
using ToDoApi.Models;

namespace ToDoApi_xUnit.Test.IntegrationTest
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        public string DbName { get; set; } = Guid.NewGuid().ToString();

        public CustomWebApplicationFactory()
        {            
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove the existing DbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<TodoContext>));
                if (descriptor != null) services.Remove(descriptor);

                // Add DbContext using InMemory for testing
                services.AddDbContext<TodoContext>(options =>
                {
                    options.UseInMemoryDatabase(DbName);
                });

                // Build the provider and seed data
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<TodoContext>();
                db.Database.EnsureCreated();

                // optional seed
                db.TodoItems.Add(new TodoItem { Name = "Test 1" });
                db.SaveChanges();
            });
        }

        /// <summary>
        /// Method to reset DB between tests
        /// </summary>
        public void ResetDatabase()
        {
            using var scope = Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TodoContext>();
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
        }
    }
}

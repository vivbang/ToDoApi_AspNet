using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoApi.Controllers;
using ToDoApi.Data;
using ToDoApi.Models;

namespace ToDoApi_xUnit.Test.Controller
{
    public class TodoItemsControllerTests
    {
        private static TodoContext CreateToDoContext(string dbName)
        {
            var option = new DbContextOptionsBuilder<TodoContext>()
                .UseInMemoryDatabase(dbName)
                .Options;

            return new TodoContext(option);

        }

        [Fact]
        public async Task GetToDoItems_ReturnsAllItems()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            var context = CreateToDoContext(dbName);
            context.TodoItems.AddRange(
                new TodoItem { Name = "New Test Item1", IsComplete = false },
                new TodoItem { Name = "New Test Item2", IsComplete = true }
            );
            await context.SaveChangesAsync();

            var controller = new ToDoItemController(context);

            // Act
            var result = await controller.GetToDoItems();
            var items = result.Value;

            // Assert
            items.Should().NotBeNull();
            items.Should().HaveCount(2);            
        }

        [Fact]
        public async Task GetToDoItem_ReturnsItem_WhenIdIsValid()
        {
            // Arrange
            (TodoItem newItem, ToDoItemController controller) = await CreateControllerWithOneNewItem();

            // Act
            var result = await controller.GetToDoItem(newItem.Id);
            var item = result.Value;

            // Assert
            // Use the null-forgiving operator sparingly and only when you are sure a value cannot be null.
            // Prefer explicit null checks and clear code to prevent runtime errors.
            // Here test will fail if the value is null.So using null-forgiving operator is acceptable.
            item.Should().NotBeNull();
            item!.Id.Should().Be(newItem.Id);
            item.Name.Should().Be("Test Item");
        }           

        [Fact]  
        public async Task GetToDoItem_ReturnsNotFound_WhenIdIsInvalid()
        {
            // Arrange
            var controller = await CreateControllerWithNotem();

            // Act
            // Assuming 999 does not exist
            var result = await controller.GetToDoItem(999); 

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task PostToDoItem_CreatesNewItem()
        {
            // Arrange
            var controller = await CreateControllerWithNotem();
            var newItem = new TodoItem { Name = "New Test Item", IsComplete = false };

            // Act
            var result = await controller.PostToDoItem(newItem);
            var createdAtActionResult = result.Result as CreatedAtActionResult;
            var createdItem = createdAtActionResult?.Value as TodoItem;

            // Assert
            createdAtActionResult.Should().NotBeNull();
            createdAtActionResult!.ActionName.Should().Be(nameof(controller.GetToDoItem));
            createdItem.Should().NotBeNull();
            createdItem!.Name.Should().Be("New Test Item");
            createdItem.IsComplete.Should().BeFalse();
        }

        [Fact]
        public async Task PutToDoItem_UpdateItem_WhenIdIsValid()
        {
            // Arrange
            (TodoItem newItem, ToDoItemController controller) = await CreateControllerWithOneNewItem();

            // Act
            newItem.Name = "Updated Name";
            var result = await controller.PutToDoItem(newItem.Id, newItem);

            // Assert
            result.Should().BeOfType<NoContentResult>();            
        }

        [Fact]
        public async Task PutToDoItem_UpdateItem_WhenIdIsInvalid()
        {
            // Arrange
            (TodoItem newItem, ToDoItemController controller) = await CreateControllerWithOneNewItem();

            // Act
            var invalidUpdateItem = new TodoItem {Name = "New Test Item", IsComplete=false};
            var result = await controller.PutToDoItem(invalidUpdateItem.Id, newItem);

            // Assert
            result.Should().BeOfType<BadRequestResult>();
        }

        [Fact]
        public async Task DeleteToDoItem_DeleteItem_WhenIdIsValid()
        {
            // Arrange
            (TodoItem newItem, ToDoItemController controller) = await CreateControllerWithOneNewItem();

            // Act
            var result = await controller.DeleteToDoItem(newItem.Id);

            // Assert
            result.Should().BeOfType<NoContentResult>();
        }

        [Fact]
        public async Task DeleteToDoItem_DeleteItem_WhenIdIsInValid()
        {
            // Arrange
            var controller = await CreateControllerWithNotem();
            var newItem = new TodoItem { Name = "New Test Item", IsComplete = false };

            // Act
            var result = await controller.DeleteToDoItem(newItem.Id);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        private static async Task<(TodoItem newItem, ToDoItemController controller)> CreateControllerWithOneNewItem()
        {
            var dbName = Guid.NewGuid().ToString();
            var context = CreateToDoContext(dbName);
            var newItem = new TodoItem { Name = "Test Item", IsComplete = false };
            context.TodoItems.Add(newItem);
            await context.SaveChangesAsync();
            var controller = new ToDoItemController(context);
            return (newItem, controller);
        }

        private static async Task<ToDoItemController> CreateControllerWithNotem()
        {
            var dbName = Guid.NewGuid().ToString();
            var context = CreateToDoContext(dbName);
            var controller = new ToDoItemController(context);
            return controller;
        }
    }
}

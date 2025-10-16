using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using ToDoApi.Models;

namespace ToDoApi_xUnit.Test.IntegrationTest
{   
    public class ToDoApiIntegrationTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
    {
        private readonly CustomWebApplicationFactory _factory;

        public ToDoApiIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;

        }

        Task IAsyncLifetime.InitializeAsync()
        {
            // runs before each test
            _factory.ResetDatabase();
            return Task.CompletedTask;
        }

        Task IAsyncLifetime.DisposeAsync()
        {
            return Task.CompletedTask; 
        }

        [Fact]
        public async Task GetAll_ReturnAllToDoItems()
        {
            using var client = _factory.CreateClient();
            await InsertItemIntoDatabase(client, "ïtem1");
            await InsertItemIntoDatabase(client, "ïtem2");

            var result = await client.GetFromJsonAsync<List<TodoItem>>("api/ToDoItem");
            result.Should().NotBeNull();
            result!.Count.Should().Be(2);
        }

        [Fact]
        public async Task GetItemById_ReturnItemByGivenId()
        {
            using var client = _factory.CreateClient();
            var itemName = Guid.NewGuid().ToString();
            var resMsg = await InsertItemIntoDatabase(client, itemName);

            var createdItem = await resMsg.Content.ReadFromJsonAsync<TodoItem>();
            var createdItemId = createdItem?.Id;
            var result = await client.GetFromJsonAsync<TodoItem>($"api/ToDoItem/{createdItemId}");
            result.Should().NotBeNull();
            result!.Name.Should().Be(itemName);
        }

        [Fact]
        public async Task PutAndDeleteTodoItem_UpdateTheItem()
        {
            var updatedName = "UpdatedName";
            using var client = _factory.CreateClient();
            
            //Create Item
            var itemName = Guid.NewGuid().ToString();
            var resMsg = await InsertItemIntoDatabase(client, itemName);

            var createdItem = await resMsg.Content.ReadFromJsonAsync<TodoItem>();
            createdItem.Should().NotBeNull();
            createdItem!.Name = updatedName;
            var createdItemId = createdItem!.Id;


            // Put Item
            var putResponse = await client.PutAsJsonAsync($"api/ToDoItem/{createdItemId}", createdItem);
            putResponse.EnsureSuccessStatusCode();
            putResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            //Check whether item is updated
            var updatedItem = await client.GetFromJsonAsync<TodoItem>($"api/ToDoItem/{createdItemId}");
            updatedItem.Should().NotBeNull();
            updatedItem!.Name.Should().Be(updatedName);

            // Delete Item
            var deleteResponse = await client.DeleteAsync($"api/ToDoItem/{createdItemId}");
            deleteResponse.Should().NotBeNull();
            deleteResponse.EnsureSuccessStatusCode();
            deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            // Check item is deleted
            var getResponse = await client.GetAsync($"api/ToDoItem/{createdItemId}");
            getResponse.Should().NotBeNull();
            getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        private static async Task<HttpResponseMessage> InsertItemIntoDatabase(HttpClient client, string itemName)
        {
            var newItem1 = new TodoItem { Name = itemName };

            var postResult = await client.PostAsJsonAsync<TodoItem>("api/ToDoItem", newItem1);
            postResult.EnsureSuccessStatusCode();

            return postResult;
        }       
    }
}

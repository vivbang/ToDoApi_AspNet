using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoApi.Data;
using ToDoApi.Models;

namespace ToDoApi.Controllers
{
    /// <summary>
    /// Controller for managing ToDo items.
    /// </summary>    
    [ApiController]
    [Route("api/[controller]")]
    public class ToDoItemController : ControllerBase
    {
        private readonly TodoContext _context;

        public ToDoItemController(TodoContext context)
        {
            _context = context;
        }

        // GET: api/ToDoItem
        /// <summary>
        /// Retrieves all ToDo items.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoItem>>> GetToDoItems()
        {
            return await _context.TodoItems.ToListAsync();
        }

        // GET : api/ToDoItem/5
        /// <summary>
        /// Retrieves a specific ToDo item by ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>ToDoItem otherwise <see cref="NotFoundResult"/></returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItem>> GetToDoItem(long id)
        {
            var toDoItem = await _context.TodoItems.FindAsync(id);
            if (toDoItem == null)
            {
                return NotFound();
            }
            return toDoItem;
        }

        // POST : api/ToDoItems
        /// <summary>
        /// Creates a new ToDo item.
        /// </summary>
        /// <param name="toDoItem"></param>
        /// <returns>Response with created item location in header otherwise <see cref="BadRequestResult"/></returns>
        [HttpPost]
        public async Task<ActionResult<TodoItem>> PostToDoItem(TodoItem toDoItem)
        {
            _context.TodoItems.Add(toDoItem);
            await _context.SaveChangesAsync();

            // It also adds a Location header to the response, pointing to the URI where the newly created resource can be retrieved.
            return CreatedAtAction(nameof(GetToDoItem), new { id = toDoItem.Id }, toDoItem);           
        }

        // PUT : api/ToDoItems/5
        /// <summary>
        /// Updates an existing ToDo item.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="item"></param>
        /// <returns>NoContend if success otherwise BadRequest Or NotFound</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutToDoItem(long id, TodoItem item)
        {
            if(id != item.Id)
            {
                return BadRequest();
            }

            // Entry provides access to the change tracking information and operations for a given entity.
            _context.Entry(item).State = EntityState.Modified;
            _context.TodoItems.Update(item);

            try
            {
                await _context.SaveChangesAsync();
            }
            // If a concurrency conflict is detected (e.g., another user has modified the same entity), it catches the DbUpdateConcurrencyException.
            catch (DbUpdateConcurrencyException ex) { 
                if(!ToDoItemExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            
            return NoContent();
        }

        // DELETE : api/ToDoItems/5
        /// <summary>
        /// Deletes a specific ToDo item by ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>NoContend if sucess oterwise NotFound OR BadRequest</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteToDoItem(long id)
        {
            var todoItem = await _context.TodoItems.FindAsync(id);
            if (todoItem == null)
            {
                return NotFound();
            }

            _context.TodoItems.Remove(todoItem);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ToDoItemExists(long id)
        {
            return _context.TodoItems.Any(x => x.Id == id);
        }
    }
}

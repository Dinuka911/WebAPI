using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace TodoWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [EnableCors("AllowOrigin")]
    public class TodoController : ControllerBase
    {
        private static List<TodoItem> _todos = new List<TodoItem>() 
        {
            new TodoItem() { Id=1 ,Task ="Task 1"},
            new TodoItem() { Id=2 ,Task ="Task 2"},
            new TodoItem() { Id=3 ,Task ="Task 3"}
        };
        private static int _nextId = 4;

        [HttpGet(Name = "GetTodoList")]
        public ActionResult<IEnumerable<TodoItem>> Get()
        {
            
            return Ok(_todos);
        }
        [HttpPost(Name ="PostTodoList")]
        public ActionResult<TodoItem> Post([FromBody] TodoCreateRequest request)
        {
            var todo = new TodoItem { Id = _nextId++, Task = request.Task };
            _todos.Add(todo);
            return CreatedAtAction(nameof(Get), new { id = todo.Id }, todo);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = _todos.FirstOrDefault(t => t.Id == id);
            if (item == null) return NotFound();
            _todos.Remove(item);
            return NoContent();
        }
    }

    public class TodoItem
    {
        public int Id { get; set; }
        public string Task { get; set; } = string.Empty;
    }
    public class TodoCreateRequest
    {
        public string Task { get; set; } = string.Empty;
    }
}

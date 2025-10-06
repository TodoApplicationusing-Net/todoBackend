using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using WebApplication1.Data;
using WebApplication1.Models.Domain;
using WebApplication1.Models.Dto;

namespace WebApplication1.Controllers
{

    [Route("[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly TodoDbContext dbContext;
        public TodoController(TodoDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var todos = dbContext.TodoItems.ToList();

            var todosDto = new List<TodoItemsDto>();
            foreach (var todosItem in todos)
            {
                todosDto.Add(
                    new TodoItemsDto()
                    {
                        Id = todosItem.Id,
                        Title = todosItem.Title,
                        IsComplete = todosItem.IsComplete
                    });
            }

            return Ok(todosDto);
        }



        [HttpGet]
        [Route("{id:Guid}")]
        public IActionResult GetTodoById([FromRoute] Guid id)
        {

            var todos = dbContext.TodoItems.Find(id);

            if (todos == null)
            {

                return NotFound();
            }

            var todosDto = new TodoItemsDto()
            {
                Id = todos.Id,
                Title = todos.Title,
                IsComplete = todos.IsComplete
            };
            return Ok(todosDto);

        }


        [HttpPost]
        public IActionResult Create([FromBody] AddTodoRequestDtos addTodoRequestDto)
        {
            var addTodoRequest = new TodoItem
            {
                Title = addTodoRequestDto.Title,
                IsComplete = addTodoRequestDto.IsComplete,
            };

            dbContext.TodoItems.Add(addTodoRequest);
            dbContext.SaveChanges();
            return CreatedAtAction(nameof(GetTodoById), new { Id = addTodoRequest.Id }, addTodoRequestDto);
        }



        [HttpPut]
        [Route("{id:Guid}")]

        public IActionResult Update([FromRoute] Guid id, [FromBody] TodoUpdateDto todoUpdateDto)
        {
            var todos = dbContext.TodoItems.FirstOrDefault(x => x.Id == id);

            if(todos == null)
            {
                return NotFound();
            }

            //map Dto to Domain Model
            todos.Title = todoUpdateDto.Title;
            todos.IsComplete = todoUpdateDto.IsComplete;

            dbContext.SaveChanges();


            var addTodo = new TodoItemsDto
            {
               Id = todos.Id,
               Title = todos.Title,
               IsComplete = todos.IsComplete,
            };


            return Ok(addTodo);
        }


        [HttpDelete]
        [Route("{id:Guid}")]
        public IActionResult Delete([FromRoute] Guid id)
        {

            var todo = dbContext.TodoItems.FirstOrDefault(x => x.Id == id);
            if (todo == null) { return NotFound(); }

            dbContext.TodoItems.Remove(todo);
            dbContext.SaveChanges();

            return NoContent();
        }


    }
}



  /*
         this is for the manual way of sending the data 
         var todo = new List<TodoItem> {
            new TodoItem
            {
                Id = Guid.NewGuid(),
                Title = "Test",
                IsComplete = true
            },
            new TodoItem {
            Id = Guid.NewGuid(),
            Title = "Test2",
            IsComplete = false
            }
middlewares 
        }; */
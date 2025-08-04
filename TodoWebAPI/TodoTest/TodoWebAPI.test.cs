using Microsoft.AspNetCore.Mvc;
using TodoWebAPI.Controllers;

namespace TodoApi.Tests
{
    public class TodoControllerTests
    {
        private TodoController _controller;
        [SetUp]
        public void Setup()
        {
            _controller = new TodoController();
        }
        [Test]
        public void Get_ReturnsTodoList_AsOkResult()
        {
            // Act
            var result = _controller.Get();
            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result.Result);
            var okResult = result.Result as OkObjectResult;
            Assert.IsInstanceOf<IEnumerable<TodoItem>>(okResult.Value);
        }

        [Test]
        public void Post_ValidTodoRequest_ReturnsCreatedAtActionResult()
        {
            // Arrange
            var request = new TodoCreateRequest
            {
                Task = "task"
            };
            // Act
            var result = _controller.Post(request);
            // Assert
            Assert.IsInstanceOf<CreatedAtActionResult>(result.Result);
            var createdResult = result.Result as CreatedAtActionResult;
            Assert.IsNotNull(createdResult);
            Assert.AreEqual(nameof(_controller.Get), createdResult.ActionName);
            var createdTodo = createdResult.Value as TodoItem;
            Assert.IsNotNull(createdTodo);
            Assert.AreEqual(request.Task, createdTodo.Task);
        }

        [Test]
        public void Delete_ExistingId_ReturnsNoContent()
        {
            // Act
            var result = _controller.Delete(1); // Assuming first ID is 1
            // Assert
            Assert.IsInstanceOf<NoContentResult>(result);
        }
        [Test]
        public void Delete_NonExistingId_ReturnsNotFound()
        {
            // Act
            var result = _controller.Delete(999);
            // Assert
            Assert.IsInstanceOf<NotFoundResult>(result);
        }
    }
}
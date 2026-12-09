using FocusFlow.Api.DTOs.TaskDTOs;
using FocusFlow.Api.Extensions;
using FocusFlow.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusFlow.Api.Controllers {
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService) {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTasks() {
            var tasks = await _taskService.GetTasksAsync(User.GetUserId());

            return Ok(tasks);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetTask(long id) {
            var task = await _taskService.GetTaskByIdAsync(
                id,
                User.GetUserId());

            if (task is null)
                return NotFound(new { message = "Task not found." });

            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask(
            [FromBody] CreateTaskDto request) {
            var task = await _taskService.CreateTaskAsync(
                request,
                User.GetUserId());

            if (task is null)
                return BadRequest(new {
                    message = "User or goal not found."
                });

            return CreatedAtAction(
                nameof(GetTask),
                new { id = task.Id },
                task
            );
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateTask(
            long id,
            [FromBody] UpdateTaskDto request) {
            var task = await _taskService.UpdateTaskAsync(
                id,
                request,
                User.GetUserId());

            if (task is null)
                return NotFound(new {
                    message = "Task or goal not found."
                });

            return Ok(task);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteTask(long id) {
            var deleted = await _taskService.DeleteTaskAsync(
                id,
                User.GetUserId());

            if (!deleted)
                return NotFound(new { message = "Task not found." });

            return NoContent();
        }
    }
}

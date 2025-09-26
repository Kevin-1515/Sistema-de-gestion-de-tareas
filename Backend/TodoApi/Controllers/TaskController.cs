using Microsoft.AspNetCore.Mvc;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        [HttpGet("{userId}")]
        public IActionResult GetAll(int userId)
        {
            var user = InMemoryData.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return NotFound(new { message = "Usuario no encontrado" });

            return Ok(user.Tasks);
        }

        [HttpPost("{userId}")]
        public IActionResult Create(int userId, TaskItem task)
        {
            var user = InMemoryData.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return NotFound(new { message = "Usuario no encontrado" });

            //  Validar título obligatorio
            if (string.IsNullOrWhiteSpace(task.Title))
            {
                return BadRequest(new { message = "El título de la tarea es obligatorio." });
            }

            //  Validar due date no en el pasado (si viene informado)
            if (task.DueDate != null && task.DueDate < DateTime.Now.Date)
            {
                return BadRequest(new { message = "La fecha de vencimiento no puede estar en el pasado." });
            }

            task.Id = user.Tasks.Count + 1;
            task.UserId = user.Id;
            user.Tasks.Add(task);

            return Ok(task);
        }

        [HttpPut("{userId}/{taskId}")]
        public IActionResult Update(int userId, int taskId, TaskItem updatedTask)
        {
            var user = InMemoryData.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return NotFound(new { message = "Usuario no encontrado" });

            var task = user.Tasks.FirstOrDefault(t => t.Id == taskId);
            if (task == null) return NotFound(new { message = "Tarea no encontrada" });

            //  Validar título obligatorio
            if (string.IsNullOrWhiteSpace(updatedTask.Title))
            {
                return BadRequest(new { message = "El título de la tarea es obligatorio." });
            }

            //  Validar due date no en el pasado (si viene informado)
            if (updatedTask.DueDate != null && updatedTask.DueDate < DateTime.Now.Date)
            {
                return BadRequest(new { message = "La fecha de vencimiento no puede estar en el pasado." });
            }

            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;
            task.Status = updatedTask.Status;
            task.DueDate = updatedTask.DueDate;

            return Ok(task);
        }

        [HttpDelete("{userId}/{taskId}")]
        public IActionResult Delete(int userId, int taskId)
        {
            var user = InMemoryData.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return NotFound(new { message = "Usuario no encontrado" });

            var task = user.Tasks.FirstOrDefault(t => t.Id == taskId);
            if (task == null) return NotFound(new { message = "Tarea no encontrada" });

            user.Tasks.Remove(task);
            return Ok(new { message = $"Tarea {taskId} eliminada correctamente." });
        }
    }
}
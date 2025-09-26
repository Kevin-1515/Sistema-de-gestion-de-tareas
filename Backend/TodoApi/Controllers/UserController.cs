using Microsoft.AspNetCore.Mvc;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        [HttpPost("register")]
        public IActionResult Register(User user)
        {
            //  Validar correo duplicado
            if (InMemoryData.Users.Any(u => u.Email == user.Email))
            {
                return BadRequest(new { message = "El correo ya está registrado." });
            }

            //  Validar nombre de usuario duplicado
            if (InMemoryData.Users.Any(u => u.Username == user.Username))
            {
                return BadRequest(new { message = "El nombre de usuario ya está en uso." });
            }

            //  Validar contraseña mínima
            if (string.IsNullOrWhiteSpace(user.Password) || user.Password.Length < 6)
            {
                return BadRequest(new { message = "La contraseña debe tener al menos 6 caracteres." });
            }

            //  Validar correo obligatorio
            if (string.IsNullOrWhiteSpace(user.Email))
            {
                return BadRequest(new { message = "El correo es obligatorio." });
            }

            // Asignar ID y guardar usuario
            user.Id = InMemoryData.Users.Count + 1;
            InMemoryData.Users.Add(user);

            return Ok(new { message = "Usuario registrado con éxito.", user });
        }

        [HttpPost("login")]
        public IActionResult Login(User login)
        {
            // Validación: credenciales correctas
            var user = InMemoryData.Users.FirstOrDefault(
                u => u.Username == login.Username && u.Password == login.Password
            );

            if (user == null)
            {
                return Unauthorized(new { message = "Usuario o contraseña incorrectos." });
            }

            // Simulacion token JWT
            var token = $"simulated-jwt-token-{user.Id}";

            return Ok(new { token = $"simulated-jwt-token-for-user-{user.Id}", userId = user.Id });
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(InMemoryData.Users);
    }
}
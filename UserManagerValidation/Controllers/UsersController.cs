using Microsoft.AspNetCore.Mvc;
using UserManagerValidation.Models;

namespace UserManagerValidation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // POST: api/users
        [HttpPost]
        public IActionResult CreateUser([FromBody] UserCreateDto dto)
        {
            // Автоматична перевірка валідації (ModelState сама перевіряє атрибути з моделі)
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Якщо все успішно — повертаємо статус 200 OK і створеного користувача
            return Ok(new
            {
                Message = "Користувач успішно пройшов валідацію!",
                Data = dto
            });
        }
    }
}
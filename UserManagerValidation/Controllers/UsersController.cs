using Microsoft.AspNetCore.Mvc;
using UserManagerValidation.Models;

namespace UserManagerValidation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateUser([FromBody] UserCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(new
            {
                Message = "Користувач успішно пройшов валідацію!",
                Data = dto
            });
        }
    }
}

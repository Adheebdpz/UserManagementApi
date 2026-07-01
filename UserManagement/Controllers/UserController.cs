using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Datas;
using UserManagement.Models;
using UserManagement.Models.Entities;

namespace UserManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext dbContext;

        public UserController(AppDbContext dbContext)
        {
           this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllUser()
        
        {
            var users = dbContext.Users.ToList();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            try
            {
                var user = dbContext.Users.Find(id);
                if (user is null)
                {
                    return NotFound("User Not Found");
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost]
        public IActionResult AddUser(AddUserDto addUserDto)
        {
            try
            {
                var user = new User()
                {
                    FirstName = addUserDto.FirstName,
                    LastName = addUserDto.LastName,
                    Email = addUserDto.Email,
                    Phone = addUserDto.Phone,
                    CreatedDate = DateTime.Now,

                };
                var existingEmail = dbContext.Users.FirstOrDefault(u => u.Email == addUserDto.Email);
                if (existingEmail is not null)
                {
                    return BadRequest("Email is already exist.");
                }

                dbContext.Add(user);
                dbContext.SaveChanges();
                return Created("", new
                {
                    user.Id,
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    user.Phone,
                    CreatedDate = user.CreatedDate.ToString("dd-MM-yyyy hh:mm:ss tt")
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, UpdateUserDto updateUserDto)
        {
            try
            {
               
                var user = dbContext.Users.Find(id);
                if (user is null)
                {
                    return NotFound("User Not Found");
                }
                user.FirstName = updateUserDto.FirstName;
                user.LastName = updateUserDto.LastName;
                user.Email = updateUserDto.Email;
                user.Phone = updateUserDto.Phone;
                var existingEmail = dbContext.Users.FirstOrDefault(u => u.Email == updateUserDto.Email);
                if (existingEmail is not null)
                {
                    return BadRequest("The entered email is Exists");
                }

                dbContext.SaveChanges();
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUserById(int id)
        {
            try
            {
                var user = dbContext.Users.Find(id);
                if (user is null)
                {
                    return NotFound("User Not Found");
                }
                dbContext.Remove(user);
                dbContext.SaveChanges();
                return Ok("User Removed");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

    }
}

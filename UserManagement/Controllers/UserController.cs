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
            var user = dbContext.Users.Find(id);
            if (user is null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPost]
        public IActionResult AddUser(AddUserDto addUserDto)
        {
            var user = new User()
            {
                FirstName = addUserDto.FirstName,
                LastName = addUserDto.LastName,
                Email = addUserDto.Email,
                Phone = addUserDto.Phone,
                CreatedDate = DateTime.Now,

            };
            dbContext.Add(user);
            dbContext.SaveChanges();
            return Created();
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, UpdateUserDto updateUserDto)
        {
            var user = dbContext.Users.Find(id);
            if (user is null)
            {
                return NotFound();
            }
            user.FirstName = updateUserDto.FirstName;
            user.LastName = updateUserDto.LastName;
            user.Email = updateUserDto.Email;
            user.Phone = updateUserDto.Phone;

            dbContext.SaveChanges();
            return Ok(user);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUserById(int id)
        {
            var user = dbContext.Users.Find(id);
            if(user is null)
            {
                return NotFound();
            }
            dbContext.Remove(user);
            dbContext.SaveChanges();
            return Ok();
        }

    }
}

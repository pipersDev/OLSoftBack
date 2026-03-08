using IntegralTest.Application.Interfaces;
using IntegralTest.Domain.Entities;
using IntegralTest.Infrastructure.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;

namespace IntegralTest.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUser _userService) : ControllerBase
    {

        private readonly IUser _IUserService = _userService;

        // GET: api/Users
        [HttpGet]
        public Task<IEnumerable<User>> GetUsers()
        {
            return _IUserService.GetUsers();
        }

        // GET: api/Users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var users = await _IUserService.GetUserById(id);
            var user = users?.FirstOrDefault();
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        // PUT: api/Users/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, User user)
        {
            var userUPD = await _IUserService.UpdateUser(id, user);
            return userUPD != null ? Ok(userUPD) : NotFound();
        }

        // POST: api/Users
        [HttpPost]
        public async Task<ActionResult<User>> Create(User user)
        {
            var createdUser = await _IUserService.CreateUser(user);
            if (createdUser != null) {
                return CreatedAtAction(nameof(GetUser), new { id = createdUser.UserId }, createdUser);
            }
            return Ok(user);
        }

        // DELETE: api/Users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _IUserService.DeleteUser(id);
            if (user != null) {
                return Ok(user);
            }
            return BadRequest();
        }

        [HttpPost("login")]
        public async Task<ActionResult<object>> Login([FromBody] User login)
        {
            var response = await _IUserService.LoginUser(login);

            if (response == null)
            {
                Unauthorized();
            }
            return Ok(response);
        }

        

    }
}

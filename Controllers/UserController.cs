using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using System.Collections.Generic;
using System.Linq;
using Swashbuckle.AspNetCore.Annotations;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static readonly List<User> Users = new()
        {
            new User { Id = 1, FirstName = "Alice", LastName = "Johnson", Email = "alice@techhive.com", Department = "HR" },
            new User { Id = 2, FirstName = "Bob", LastName = "Smith", Email = "bob@techhive.com", Department = "IT" }
        };

        [HttpGet]
        [SwaggerOperation(
            Summary = "Retrieve a paginated list of users",
            Description = "Returns a list of users with optional pagination using query parameters 'pageNumber' and 'pageSize'."
        )]
        [SwaggerResponse(200, "Returns the paginated list of users")]
        [SwaggerResponse(500, "Internal server error")]
        public ActionResult<IEnumerable<User>> GetUsers(
            [FromQuery, SwaggerParameter("Page number (default 1)", Required = false)] int pageNumber = 1,
            [FromQuery, SwaggerParameter("Number of users per page (default 10)", Required = false)] int pageSize = 10)
        {
            try
            {
                if (pageNumber <= 0) pageNumber = 1;
                if (pageSize <= 0) pageSize = 10;

                var totalUsers = Users.Count;
                var totalPages = (int)Math.Ceiling(totalUsers / (double)pageSize);

                var pagedUsers = Users
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var response = new
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalPages = totalPages,
                    TotalUsers = totalUsers,
                    Users = pagedUsers
                };

                return Ok(response);
            }
            catch
            {
                return StatusCode(500, "An error occurred while retrieving users.");
            }
        }


        // GET: api/users/{id}
        [HttpGet("{id}")]
        public ActionResult<User> GetUser(int id)
        {
            try
            {
                var user = Users.FirstOrDefault(u => u.Id == id);
                if (user == null) return NotFound($"User with ID {id} not found.");
                return Ok(user);
            }
            catch
            {
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        // POST: api/users
        [HttpPost]
        public ActionResult<User> CreateUser([FromBody] User newUser)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                newUser.Id = Users.Any() ? Users.Max(u => u.Id) + 1 : 1;
                Users.Add(newUser);
                return CreatedAtAction(nameof(GetUser), new { id = newUser.Id }, newUser);
            }
            catch
            {
                return StatusCode(500, "Failed to create the user due to an unexpected error.");
            }
        }

        // PUT: api/users/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existingUser = Users.FirstOrDefault(u => u.Id == id);
                if (existingUser == null) return NotFound($"User with ID {id} not found.");

                existingUser.FirstName = updatedUser.FirstName;
                existingUser.LastName = updatedUser.LastName;
                existingUser.Email = updatedUser.Email;
                existingUser.Department = updatedUser.Department;

                return NoContent();
            }
            catch
            {
                return StatusCode(500, "Failed to update the user due to an unexpected error.");
            }
        }

        // DELETE: api/users/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var user = Users.FirstOrDefault(u => u.Id == id);
                if (user == null) return NotFound($"User with ID {id} not found.");

                Users.Remove(user);
                return NoContent();
            }
            catch
            {
                return StatusCode(500, "Failed to delete the user due to an unexpected error.");
            }
        }
    }
}

using EventRegistrationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventRegistrationSystem.Data;

namespace CodeAlpha_EventRegistrationSystem.Controllers
{     
        [ApiController]
        [Route("api/[controller]")]
        public class UserController : ControllerBase
        {
            private readonly DBContext _context;

            public UserController(DBContext context)
            {
                _context = context;
            }

            // GET ALL USERS
            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var users = await _context.User
                    .AsNoTracking()
                    .Select(x => new
                    {
                        x.UserId,
                        x.UserName,
                        x.UserEmail,
                        x.Role,
                        Registrations = x.Registrations.Count
                    })
                    .ToListAsync();

                return Ok(users);
            }

            // GET BY ID
            [HttpGet("{id:int}")]
            public async Task<IActionResult> GetById(int id)
            {
                var user = await _context.User
                    .Include(x => x.Registrations)
                    .ThenInclude(r => r.Event)
                    .FirstOrDefaultAsync(x => x.UserId == id);

                if (user == null)
                    return NotFound();

                return Ok(user);
            }

            // CREATE
            [HttpPost]
            public async Task<IActionResult> Create(User user)
            {
                if (string.IsNullOrWhiteSpace(user.UserEmail))
                    return BadRequest("Email required");

                await _context.User.AddAsync(user);
                await _context.SaveChangesAsync();

                return Ok(user);
            }

            // UPDATE
            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, User updated)
            {
                var user = await _context.User.FindAsync(id);
                if (user == null) return NotFound();

                user.UserName = updated.UserName;
                user.UserEmail = updated.UserEmail;
                user.Role = updated.Role;

                await _context.SaveChangesAsync();
                return Ok(user);
            }

            // DELETE
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var user = await _context.User.FindAsync(id);
                if (user == null) return NotFound();

                _context.User.Remove(user);
                await _context.SaveChangesAsync();

                return Ok("Deleted");
            }
        }
}

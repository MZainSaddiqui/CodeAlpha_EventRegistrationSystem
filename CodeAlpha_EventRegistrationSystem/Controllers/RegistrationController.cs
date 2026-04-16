using EventRegistrationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventRegistrationSystem.Data;

namespace CodeAlpha_EventRegistrationSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationsController : ControllerBase
    {
        private readonly DBContext _context;

        public RegistrationsController(DBContext context)
        {
            _context = context;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Registration
                .Include(r => r.Event)
                .Select(r => new
                {
                    r.RegistrationId,
                    r.UserEmail,
                    Event = r.Event.Title,
                    r.RegisteredAt
                })
                .ToListAsync();

            return Ok(data);
        }

        // REGISTER USER
        [HttpPost]
        public async Task<IActionResult> Register(Registration reg)
        {
            var ev = await _context.Event
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.EventId == reg.EventId);

            if (ev == null) return NotFound("Event not found");

            if (ev.Registrations.Count >= ev.MaxCapacity)
                return BadRequest("Event full");

            await _context.Registration.AddAsync(reg);
            await _context.SaveChangesAsync();

            return Ok(reg);
        }

        // CANCEL
        [HttpDelete("{id}")]
        public async Task<IActionResult> Cancel(int id)
        {
            var reg = await _context.Registration.FindAsync(id);
            if (reg == null) return NotFound();

            _context.Registration.Remove(reg);
            await _context.SaveChangesAsync();

            return Ok("Cancelled");
        }
    }
}

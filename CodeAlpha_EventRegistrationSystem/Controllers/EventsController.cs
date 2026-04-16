using EventRegistrationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventRegistrationSystem.Data; 

namespace CodeAlpha_EventRegistrationSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly DBContext _context;

        public EventsController(DBContext context)
        {
            _context = context;
        }

        // GET ALL EVENTS
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var events = await _context.Event
                .Include(e => e.Category)
                .Select(e => new
                {
                    e.EventId,
                    e.Title,
                    e.Date,
                    e.Location,
                    Category = e.Category.Name,
                    RegisteredUsers = e.Registrations.Count
                })
                .ToListAsync();

            return Ok(events);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ev = await _context.Event
                .Include(e => e.Category)
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (ev == null) return NotFound();

            return Ok(ev);
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(Event ev)
        {
            await _context.Event.AddAsync(ev);
            await _context.SaveChangesAsync();

            return Ok(ev);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Event updated)
        {
            var ev = await _context.Event.FindAsync(id);
            if (ev == null) return NotFound();

            ev.Title = updated.Title;
            ev.Description = updated.Description;
            ev.Date = updated.Date;
            ev.Location = updated.Location;
            ev.MaxCapacity = updated.MaxCapacity;

            await _context.SaveChangesAsync();
            return Ok(ev);
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _context.Event.FindAsync(id);
            if (ev == null) return NotFound();

            _context.Event.Remove(ev);
            await _context.SaveChangesAsync();

            return Ok("Deleted");
        }
    }
}
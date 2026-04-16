using EventRegistrationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventRegistrationSystem.Data;

namespace CodeAlpha_EventRegistrationSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly DBContext _context;

        public CategoryController(DBContext context)
        {
            _context = context;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var category = await _context.Category
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    EventsCount = c.Event.Count
                })
                .ToListAsync();

            return Ok(category);
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(Category cat)
        {
            await _context.Category.AddAsync(cat);
            await _context.SaveChangesAsync();

            return Ok(cat);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Category updated)
        {
            var cat = await _context.Category.FindAsync(id);
            if (cat == null) return NotFound();

            cat.Name = updated.Name;
            await _context.SaveChangesAsync();

            return Ok(cat);
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cat = await _context.Category.FindAsync(id);
            if (cat == null) return NotFound();

            _context.Category.Remove(cat);
            await _context.SaveChangesAsync();

            return Ok("Deleted");
        }
    }
}

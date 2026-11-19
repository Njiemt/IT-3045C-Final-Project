using FinalProject.Api.Data;
using FinalProject.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HobbiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HobbiesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Hobbies?id=3
        // If id is null or 0, return the first five hobbies.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Hobby>>> Get(int? id)
        {
            if (id == null || id == 0)
            {
                return await _context.Hobbies.OrderBy(h => h.HobbyId).Take(5).ToListAsync();
            }

            var hobby = await _context.Hobbies.FindAsync(id);
            if (hobby == null)
            {
                return NotFound();
            }

            return new List<Hobby> { hobby };
        }

        // POST: api/Hobbies
        [HttpPost]
        public async Task<ActionResult<Hobby>> Create(Hobby hobby)
        {
            hobby.HobbyId = 0; // let the database assign the key
            _context.Hobbies.Add(hobby);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = hobby.HobbyId }, hobby);
        }

        // PUT: api/Hobbies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Hobby hobby)
        {
            if (id != hobby.HobbyId)
            {
                return BadRequest("Id in the URL does not match the hobby's id.");
            }

            var existing = await _context.Hobbies.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Name = hobby.Name;
            existing.Category = hobby.Category;
            existing.HoursPerWeek = hobby.HoursPerWeek;
            existing.YearsPracticing = hobby.YearsPracticing;
            existing.IsIndoor = hobby.IsIndoor;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Hobbies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var hobby = await _context.Hobbies.FindAsync(id);
            if (hobby == null)
            {
                return NotFound();
            }

            _context.Hobbies.Remove(hobby);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}

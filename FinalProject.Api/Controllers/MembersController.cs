using FinalProject.Api.Data;
using FinalProject.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MembersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Members?id=1
        // If id is null or 0, return the first five members.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Members>>> Get(int? id)
        {
            if (id == null || id == 0)
            {
                return await _context.Members
                    .OrderBy(member => member.MemberID)
                    .Take(5)
                    .ToListAsync();
            }

            var member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return NotFound();
            }

            return new List<Members> { member };
        }

        // POST: api/Members
        [HttpPost]
        public async Task<ActionResult<Members>> Create(Members member)
        {
            member.MemberID = 0;
            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = member.MemberID }, member);
        }

        // PUT: api/Members/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Members member)
        {
            if (id != member.MemberID)
            {
                return BadRequest("Id in the URL does not match the member's id.");
            }

            var existing = await _context.Members.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.FullName = member.FullName;
            existing.Birthdate = member.Birthdate;
            existing.CollegeProgram = member.CollegeProgram;
            existing.YearInProgram = member.YearInProgram;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Members/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return NotFound();
            }

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}

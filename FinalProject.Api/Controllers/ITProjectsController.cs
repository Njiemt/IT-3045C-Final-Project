using FinalProject.Api.Data;
using FinalProject.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ITProjectsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ITProjectsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/ITProjects?id=1
        // If id is null or 0, return the first five IT projects.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ITProject>>> Get(int? id)
        {
            if (id == null || id == 0)
            {
                return await _context.ITProjects
                    .OrderBy(project => project.ITProjectId)
                    .Take(5)
                    .ToListAsync();
            }

            var project = await _context.ITProjects.FindAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            return new List<ITProject> { project };
        }

        // POST: api/ITProjects
        [HttpPost]
        public async Task<ActionResult<ITProject>> Create(ITProject project)
        {
            project.ITProjectId = 0;
            _context.ITProjects.Add(project);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = project.ITProjectId }, project);
        }

        // PUT: api/ITProjects/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ITProject project)
        {
            if (id != project.ITProjectId)
            {
                return BadRequest("Id in the URL does not match the IT project's id.");
            }

            var existing = await _context.ITProjects.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Name = project.Name;
            existing.Description = project.Description;
            existing.LearningObjectives = project.LearningObjectives;
            existing.Technologies = project.Technologies;
            existing.IsCompleted = project.IsCompleted;
            existing.CompletionDate = project.CompletionDate;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/ITProjects/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var project = await _context.ITProjects.FindAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            _context.ITProjects.Remove(project);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}

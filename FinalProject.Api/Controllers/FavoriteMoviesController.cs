using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProject.Api.Models;
using FinalProject.Api.Data;

namespace FinalProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoriteMoviesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FavoriteMoviesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/FavoriteMovies or api/FavoriteMovies?id=1 or api/FavoriteMovies?id=0
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FavoriteMovie>>> GetFavoriteMovies([FromQuery] int? id)
        {
            if (!id.HasValue || id.Value == 0)
            {
                return await _context.FavoriteMovies
                    .Take(5)
                    .ToListAsync();
            }

            var favoritemovie = await _context.FavoriteMovies.FindAsync(id.Value);

            if (favoritemovie == null)
            {
                return NotFound();
            }

            return Ok(new List<FavoriteMovie> { favoritemovie });
        }

        // PUT: api/FavoriteMovies/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFavoriteMovie(int id, FavoriteMovie favoritemovie)
        {
            if (id != favoritemovie.MovieId)
            {
                return BadRequest();
            }

            _context.Entry(favoritemovie).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FavoriteMovieExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/FavoriteMovies
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<FavoriteMovie>> PostFavoriteMovie(FavoriteMovie favoritemovie)
        {
            _context.FavoriteMovies.Add(favoritemovie);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFavoriteMovies), new { id = favoritemovie.MovieId }, favoritemovie);
        }

        // DELETE: api/FavoriteMovies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFavoriteMovie(int id)
        {
            var favoritemovie = await _context.FavoriteMovies.FindAsync(id);
            if (favoritemovie == null)
            {
                return NotFound();
            }

            _context.FavoriteMovies.Remove(favoritemovie);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FavoriteMovieExists(int id)
        {
            return _context.FavoriteMovies.Any(e => e.MovieId == id);
        }
    }
}
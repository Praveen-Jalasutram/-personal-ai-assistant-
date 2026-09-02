using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalAssistant.Core.Models;
using PersonalAssistant.Data;

namespace PersonalAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoutinesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RoutinesController> _logger;

        public RoutinesController(ApplicationDbContext context, ILogger<RoutinesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DailyRoutine>>> GetRoutines()
        {
            _logger.LogInformation("Fetching all daily routines");
            var routines = await _context.DailyRoutines.ToListAsync();
            return Ok(routines);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DailyRoutine>> GetRoutine(Guid id)
        {
            var routine = await _context.DailyRoutines.FindAsync(id);
            if (routine == null)
            {
                return NotFound();
            }
            return Ok(routine);
        }

        [HttpPost]
        public async Task<ActionResult<DailyRoutine>> CreateRoutine(DailyRoutine routine)
        {
            _logger.LogInformation("Creating new routine: {Title}", routine.Title);
            _context.DailyRoutines.Add(routine);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetRoutine), new { id = routine.Id }, routine);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoutine(Guid id, DailyRoutine routine)
        {
            if (id != routine.Id)
            {
                return BadRequest();
            }

            _context.Entry(routine).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.DailyRoutines.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoutine(Guid id)
        {
            var routine = await _context.DailyRoutines.FindAsync(id);
            if (routine == null)
            {
                return NotFound();
            }

            _context.DailyRoutines.Remove(routine);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}

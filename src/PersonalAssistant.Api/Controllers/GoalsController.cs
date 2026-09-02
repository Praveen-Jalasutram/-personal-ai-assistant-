using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalAssistant.Core.Models;
using PersonalAssistant.Data;

namespace PersonalAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GoalsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<GoalsController> _logger;

        public GoalsController(ApplicationDbContext context, ILogger<GoalsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LearningGoal>>> GetGoals()
        {
            _logger.LogInformation("Fetching all learning goals");
            var goals = await _context.LearningGoals.ToListAsync();
            return Ok(goals);
        }

        [HttpPost]
        public async Task<ActionResult<LearningGoal>> CreateGoal(LearningGoal goal)
        {
            _logger.LogInformation("Creating new learning goal: {Title}", goal.ProblemTitle);
            _context.LearningGoals.Add(goal);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetGoals), new { id = goal.Id }, goal);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGoal(Guid id, LearningGoal goal)
        {
            if (id != goal.Id) return BadRequest();
            _context.Entry(goal).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGoal(Guid id)
        {
            var goal = await _context.LearningGoals.FindAsync(id);
            if (goal == null) return NotFound();
            _context.LearningGoals.Remove(goal);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}

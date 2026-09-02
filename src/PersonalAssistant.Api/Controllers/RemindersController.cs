using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalAssistant.Core.Models;
using PersonalAssistant.Data;

namespace PersonalAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RemindersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RemindersController> _logger;

        public RemindersController(ApplicationDbContext context, ILogger<RemindersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Reminder>>> GetReminders()
        {
            _logger.LogInformation("Fetching all reminders");
            var reminders = await _context.Reminders
                .OrderBy(r => r.ScheduledTime)
                .ToListAsync();
            return Ok(reminders);
        }

        [HttpGet("pending")]
        public async Task<ActionResult<IEnumerable<Reminder>>> GetPendingReminders()
        {
            var reminders = await _context.Reminders
                .Where(r => r.Status == "pending" && r.ScheduledTime <= DateTime.UtcNow)
                .ToListAsync();
            return Ok(reminders);
        }

        [HttpPost]
        public async Task<ActionResult<Reminder>> CreateReminder(Reminder reminder)
        {
            _logger.LogInformation("Creating new reminder: {Message}", reminder.Message);
            _context.Reminders.Add(reminder);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetReminders), new { id = reminder.Id }, reminder);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReminder(Guid id, Reminder reminder)
        {
            if (id != reminder.Id) return BadRequest();
            _context.Entry(reminder).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReminder(Guid id)
        {
            var reminder = await _context.Reminders.FindAsync(id);
            if (reminder == null) return NotFound();
            _context.Reminders.Remove(reminder);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}

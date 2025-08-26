using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartTimeManagementAssistant.Data;
using SmartTimeManagementAssistant.Model;

namespace SmartTimeManagementAssistant.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeManagementsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TimeManagementsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/TimeManagements
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TimeManagement>>> GetTimeManagements()
        {
            return await _context.TimeManagements.ToListAsync();
        }

        // GET: api/TimeManagements/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TimeManagement>> GetTimeManagement(int id)
        {
            var timeManagement = await _context.TimeManagements.FindAsync(id);

            if (timeManagement == null)
            {
                return NotFound();
            }

            return timeManagement;
        }

        // PUT: api/TimeManagements/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTimeManagement(int id, TimeManagement timeManagement)
        {
            if (id != timeManagement.Id)
            {
                return BadRequest();
            }

            _context.Entry(timeManagement).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TimeManagementExists(id))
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

        // POST: api/TimeManagements
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TimeManagement>> PostTimeManagement(TimeManagement timeManagement)
        {
            _context.TimeManagements.Add(timeManagement);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTimeManagement", new { id = timeManagement.Id }, timeManagement);
        }

        // DELETE: api/TimeManagements/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTimeManagement(int id)
        {
            var timeManagement = await _context.TimeManagements.FindAsync(id);
            if (timeManagement == null)
            {
                return NotFound();
            }

            _context.TimeManagements.Remove(timeManagement);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TimeManagementExists(int id)
        {
            return _context.TimeManagements.Any(e => e.Id == id);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.DTOs;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedbackController : ControllerBase
    {
        private readonly EcommerceDbContext _context;

        public FeedbackController(EcommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/Feedback
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FeedbackDto>>> GetFeedbacks()
        {
            var feedbacks = await _context.Feedbacks
                .Include(f => f.User)
                .Select(f => new FeedbackDto
                {
                    FeedbackID = f.FeedbackID,
                    UserID = f.UserID,
                    UserName = f.User.FullName,
                    Message = f.Message,
                    CreatedAt = f.CreatedAt
                })
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            return Ok(feedbacks);
        }

        // GET: api/Feedback/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FeedbackDto>> GetFeedback(int id)
        {
            var feedback = await _context.Feedbacks
                .Include(f => f.User)
                .FirstOrDefaultAsync(f => f.FeedbackID == id);

            if (feedback == null)
            {
                return NotFound();
            }

            var feedbackDto = new FeedbackDto
            {
                FeedbackID = feedback.FeedbackID,
                UserID = feedback.UserID,
                UserName = feedback.User.FullName,
                Message = feedback.Message,
                CreatedAt = feedback.CreatedAt
            };

            return Ok(feedbackDto);
        }

        // GET: api/Feedback/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<FeedbackDto>>> GetUserFeedbacks(int userId)
        {
            var feedbacks = await _context.Feedbacks
                .Include(f => f.User)
                .Where(f => f.UserID == userId)
                .Select(f => new FeedbackDto
                {
                    FeedbackID = f.FeedbackID,
                    UserID = f.UserID,
                    UserName = f.User.FullName,
                    Message = f.Message,
                    CreatedAt = f.CreatedAt
                })
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            return Ok(feedbacks);
        }

        // POST: api/Feedback/user/5
        [HttpPost("user/{userId}")]
        public async Task<ActionResult<FeedbackDto>> CreateFeedback(int userId, CreateFeedbackDto createDto)
        {
            // Check if user exists
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound("User not found");
            }

            var feedback = new Feedback
            {
                UserID = userId,
                Message = createDto.Message,
                CreatedAt = DateTime.UtcNow
            };

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();

            var feedbackDto = new FeedbackDto
            {
                FeedbackID = feedback.FeedbackID,
                UserID = feedback.UserID,
                UserName = user.FullName,
                Message = feedback.Message,
                CreatedAt = feedback.CreatedAt
            };

            return CreatedAtAction(nameof(GetFeedback), new { id = feedback.FeedbackID }, feedbackDto);
        }

        // DELETE: api/Feedback/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFeedback(int id)
        {
            var feedback = await _context.Feedbacks.FindAsync(id);
            if (feedback == null)
            {
                return NotFound();
            }

            _context.Feedbacks.Remove(feedback);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

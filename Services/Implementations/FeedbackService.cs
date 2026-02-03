using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.DTOs;
using EcommerceAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services.Implementations
{
    public class FeedbackService : IFeedbackService
    {
        private readonly EcommerceDbContext _context;

        public FeedbackService(EcommerceDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FeedbackDto>> GetAllFeedbackAsync()
        {
            return await _context.Feedbacks
                .Include(f => f.User)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => MapToDto(f))
                .ToListAsync();
        }

        public async Task<FeedbackDto?> GetFeedbackByIdAsync(int id)
        {
            var feedback = await _context.Feedbacks
                .Include(f => f.User)
                .FirstOrDefaultAsync(f => f.FeedbackID == id);

            return feedback != null ? MapToDto(feedback) : null;
        }

        public async Task<IEnumerable<FeedbackDto>> GetFeedbackByUserIdAsync(int userId)
        {
            return await _context.Feedbacks
                .Include(f => f.User)
                .Where(f => f.UserID == userId)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => MapToDto(f))
                .ToListAsync();
        }

        public async Task<FeedbackDto> CreateFeedbackAsync(int userId, CreateFeedbackDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) throw new Exception("User not found");

            var feedback = new Feedback
            {
                UserID = userId,
                Comment = dto.Comment
            };

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();

            return MapToDto(feedback, user.FullName);
        }

        public async Task<bool> DeleteFeedbackAsync(int id)
        {
            var feedback = await _context.Feedbacks.FindAsync(id);
            if (feedback == null) return false;

            _context.Feedbacks.Remove(feedback);
            await _context.SaveChangesAsync();
            return true;
        }

        private static FeedbackDto MapToDto(Feedback f, string? userName = null)
        {
            return new FeedbackDto
            {
                FeedbackID = f.FeedbackID,
                UserID = f.UserID,
                UserName = userName ?? f.User?.FullName ?? "Unknown",
                Comment = f.Comment,
                CreatedAt = f.CreatedAt
            };
        }
    }
}

using EcommerceAPI.DTOs;

namespace EcommerceAPI.Services.Interfaces
{
    public interface IFeedbackService
    {
        Task<IEnumerable<FeedbackDto>> GetAllFeedbackAsync();
        Task<FeedbackDto?> GetFeedbackByIdAsync(int id);
        Task<IEnumerable<FeedbackDto>> GetFeedbackByUserIdAsync(int userId);
        Task<FeedbackDto> CreateFeedbackAsync(int userId, CreateFeedbackDto dto);
        Task<bool> DeleteFeedbackAsync(int id);
    }
}

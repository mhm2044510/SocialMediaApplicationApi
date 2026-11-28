using SocialMediaApplicationAPI.Data;
using SocialMediaApplicationAPI.Dtos;

namespace SocialMediaApplicationAPI.Services
{
    public class NotificationService : INotificationService
    { 
        private readonly AppDbContext _context;

        public NotificationService(AppDbContext context )
        {
            _context=context;
        }
        public async Task<List<NotificationDto>> GetNotificationsByUserIdAsync(string userId)
        {
            throw new NotImplementedException();
        }
        public async Task<int> MarkAllreadAsync(string userId)
        {
            throw new NotImplementedException();

        }
    }
}

using Microsoft.AspNetCore.Http.HttpResults;
using SocialMediaApplicationAPI.Data;
using SocialMediaApplicationAPI.Data.Entities;
using SocialMediaApplicationAPI.Dtos;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace SocialMediaApplicationAPI.Services
{
    public class NotificationService : INotificationService
    { 
        private readonly AppDbContext _context;

        public NotificationService(AppDbContext context )
        {
            _context=context;
        }
        public async Task<List<NotificationDto>> GetNotificationsByUserIdAsync(Guid userId)
        {
            return await _context.Notifications
             .Where(n => n.UserId == userId)
             .Select(n => new NotificationDto(
              n.Id,
              n.UserId,
              n.Type.Name,
              n.Read,
              n.CreatedAt,
              n.PostId,
              n.CommentId,
              n.CreatorId
       ))
       .ToListAsync();
        }
        public async Task<int> MarkAllreadAsync(string userId)
        {
            throw new NotImplementedException();

        }
    }
}

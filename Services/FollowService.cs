using Microsoft.EntityFrameworkCore;
using SocialMediaApplicationAPI.Data;
using SocialMediaApplicationAPI.Data.Entities;

namespace SocialMediaApplicationAPI.Services
{
    public class FollowService : IFollowService
    {
        private readonly AppDbContext _dbContext;
        public FollowService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> ToggleFlowAsync(Guid followerId, Guid targetId)
        {

            bool followerExists = await _dbContext.Users
              .AnyAsync(u => u.Id == followerId);

            bool targetExists = await _dbContext.Users
                .AnyAsync(u => u.Id == targetId);

            if ((!followerExists || !targetExists)|| followerId== targetId)
                return false;
            Follow follow = new Follow();
            follow.FollowerId = followerId;
            follow.FollowingId = targetId;
            _dbContext.Follows.Add(follow);
            int res = await _dbContext.SaveChangesAsync();
            if (res == 0) return false;
            return true;
        }

    }
}

using SocialMediaApplicationAPI.Data;

namespace SocialMediaApplicationAPI.Services
{
    public class FollowService : IFollowService
    {
        private readonly AppDbContext _dbContext;
        public FollowService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> ToggleFlowAsync(string followerId, string targetId)
        {
            // Implement the logic to follow a user
            throw new NotImplementedException();
        }

    }
}

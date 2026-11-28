using SocialMediaApplicationAPI.Data;
using SocialMediaApplicationAPI.Dtos;

namespace SocialMediaApplicationAPI.Services
{
    public class PostService : IPostService
    { 
        private readonly AppDbContext _dbContext;
        public PostService(AppDbContext dbContext)
        {
          
            _dbContext =dbContext;
        }
        public async Task<string> CreatePostAsync(CreatePostsRequests req)
        {
            throw new NotImplementedException();
        }
        public async Task<PostDto> GetPostByIdAsync(string postId)
        {
            throw new NotImplementedException();
        }
        public async Task<List<PostDto>> GetPostsByUserAsync(string userId, int page, int pageSize)
        {
            throw new NotImplementedException();
        }
        public async Task<bool> ToggleLikeAsync(string postId, string userId)
        {
            throw new NotImplementedException();
        }
        public async Task DeletePostAsync(string postId)
        {
            throw new NotImplementedException();
        }
    }
}

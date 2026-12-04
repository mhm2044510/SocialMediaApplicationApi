using SocialMediaApplicationAPI.Data;
using SocialMediaApplicationAPI.Dtos;
using SocialMediaApplicationAPI.Data.Entities;
using Microsoft.EntityFrameworkCore;
namespace SocialMediaApplicationAPI.Services
{
    public class PostService : IPostService
    {
        private readonly AppDbContext _dbContext;
        public PostService(AppDbContext dbContext)
        {

            _dbContext = dbContext;
        }
        public async Task<CreatePostsResponse> CreatePostAsync(CreatePostsRequests req)
        {
            bool userExists = await _dbContext.Users.AnyAsync(u => u.Id == req.AuthorId);
            if (!userExists) return new CreatePostsResponse
            (
                PostId: "",
                ErrorCode: "1",
                ErrorMessage: "The specified author does not exist",
                Content: "",
                UpdatedAt: null,
                CreatedAt: null,
                AuthorId: null,
                Image: ""
            );
            Post post = new Post
            {
                AuthorId = req.AuthorId,
                Content = req.Content,
                CreatedAt = DateTime.UtcNow
            };
            _dbContext.Posts.Add(post);
            int res = await _dbContext.SaveChangesAsync();
            if (res <= 0)
            {
                return new CreatePostsResponse
                (
                    PostId: "",
                    ErrorCode: "2",
                    ErrorMessage: "Failed to insert post",
                    Content: null,
                    UpdatedAt: null,
                    CreatedAt: null,
                    AuthorId: null,
                    Image: ""
                );
            }
            else
                return new CreatePostsResponse
                (
                    PostId: post.Id.ToString(),
                    ErrorCode: "0",
                    ErrorMessage: "post created successfully",
                    Content: post.Content,
                    UpdatedAt: post.UpdatedAt,
                    CreatedAt: post.CreatedAt,
                    AuthorId: post.AuthorId,
                    Image: post.Image
                );
        }
        public async Task<CreatePostsResponse> UpdatePostByIdAsync(UpdatePostRequest req)
        {
            var post = await _dbContext.Posts.FirstOrDefaultAsync(p => p.Id == req.PostId);
            if (post == null) return new CreatePostsResponse
            (
                PostId: "",
                ErrorCode: "1",
                ErrorMessage: "The specified post does not exist",
                Content: "",
                UpdatedAt: null,
                CreatedAt: null,
                AuthorId: null,
                Image: ""
            );

            post.Content = req.Content;
            post.Image = req.Image;
            post.UpdatedAt = DateTime.UtcNow;
            int res = await _dbContext.SaveChangesAsync();
            if (res > 0)
                return new CreatePostsResponse(
                    PostId: post.Id.ToString(),
                    ErrorCode: "0",
                    ErrorMessage: "Post Updated Succssefuly",
                    Content: post.Content,
                    UpdatedAt: post.UpdatedAt,
                    CreatedAt: post.CreatedAt,
                    AuthorId: post.AuthorId,
                    Image: post.Image
                     );
            else
                return new CreatePostsResponse(
                    PostId: post.Id.ToString(),
                    ErrorCode: "0",
                    ErrorMessage: "Failed to Updated Post",
                    Content: post.Content,
                    UpdatedAt: post.UpdatedAt,
                    CreatedAt: post.CreatedAt,
                    AuthorId: post.AuthorId,
                    Image: post.Image
            );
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

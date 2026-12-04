using System.Collections.Generic;
using System.Threading.Tasks;
using SocialMediaApplicationAPI.Dtos;
namespace SocialMediaApplicationAPI.Services;
public interface IUserService
{
    Task<CreateUserResponse> CreateUserAsync(CreateUserRequest req);
    Task<UserDto> GetByUsernameAsync(string username);
    Task<List<UserDto>> SearchAsync(string term);
    Task<List<UserDto>> GetAllUsersAsync();
}
public interface IPostService
{
    Task<CreatePostsResponse> UpdatePostByIdAsync(UpdatePostRequest req);
    Task<CreatePostsResponse> CreatePostAsync(CreatePostsRequests req);
    Task<PostDto> GetPostByIdAsync(string postId);
    Task<List<PostDto>> GetPostsByUserAsync(string userId, int page, int pageSize);
    Task<bool> ToggleLikeAsync(string postId, string userId);
    Task DeletePostAsync(string postId);
}

public interface ICommentService
{
    Task<List<CommentDto>> GetCommentByPostIdAsync(string postId);
    Task<string> AddCommentAsync(CreateCommentRequest req);
}
public interface IFollowService
{
   Task<bool> ToggleFlowAsync(string followerId, string targetId);

}
public interface INotificationService
{
    Task<List<NotificationDto>> GetNotificationsByUserIdAsync(string userId);
    Task<int> MarkAllreadAsync(string userId);
}
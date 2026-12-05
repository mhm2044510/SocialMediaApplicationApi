namespace SocialMediaApplicationAPI.Dtos
{
    public record CreateUserRequest(
        string Email,
        string Username,
        string ClerkId,
        string? Name
        );
    public record CreateUserResponse(
        string UserId,
        string? ErrorMessage,
        string? ErrorCode
        );
    public record CreatePostsRequests(
        Guid AuthorId,
        string? Content,
        string? Image
        );
    public record UpdatePostRequest(
        Guid PostId,
        string? Content,
        string? Image

        );
    public record CreatePostsResponse(
        string PostId,
        string? ErrorCode,
        string? ErrorMessage,
        string? Content,
        string? Image,
        Guid? AuthorId,
        DateTime? CreatedAt,
        DateTime? UpdatedAt
        );
    public record CreateCommentRequest(
        Guid AuthorId,
        Guid PostId,
        string Content
        );
    public record CreateCommentResponse(
       Guid CommentId,
       string ErrorCode,
       string ErrorMessage
       );
    public record UserDto(
        string Id,
        string Username,
        string? Name,
        string? Bio,
        string? Image,
        int Followers,
        int Following,
        int Posts
        );
    public record PostDto(
        string Id,
        string? Content,
        string? Image,
        DateTime CreatedAt,
        string AuthorUsername,
        int LikeCount,
        int CommentCount
        );
    public record CommentDto(
        string Id,
        string Content,
        DateTime CreatedAt,
        string AuthorUsername
        );
    public record NotificationDto(
        Guid Id,
        Guid UserId,
        string Type,
        bool Read,
        DateTime CreatedAt,
        Guid? PostId,
        Guid? CommentId,
        Guid CreatorId
        );
    public record AcceptFollowerRequest(
    Guid UserId,
    Guid FollowerId
);
}

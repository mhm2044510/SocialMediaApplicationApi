namespace SocialMediaApplicationAPI.Dtos
{
    public record CreateUserRequest(
        string Email,
        string Username,
        string ClerkId,
        string? Name
        );
    public record CreatePostsRequests(
        string AuthorId,
        string? Content,
        string? Image
        );
    public record CreateCommentRequest(
        string AuthorId,
        string PostId,
        string Content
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
        string Id,
        string Type,
        bool Read,
        DateTime CreatedAt,
        string? PostId,
        string? CommentId,
        string CreatorUsername
        );
}

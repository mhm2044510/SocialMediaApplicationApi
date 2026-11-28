using SocialMediaApplicationAPI.Data;
using SocialMediaApplicationAPI.Dtos;

namespace SocialMediaApplicationAPI.Services;


public class CommentService : ICommentService
{ 

    private readonly AppDbContext _dbContext;
    public CommentService(AppDbContext dbContext)
    {
        _dbContext=dbContext;
    }
    public async Task<List<CommentDto>> GetCommentByPostIdAsync(string postId)
    {
        List<CommentDto> commentDtos = new List<CommentDto>();
        return commentDtos;
    }
    public async Task<string> AddCommentAsync(CreateCommentRequest req)
    {
        return "Comment added successfully";

    }
}

using Microsoft.EntityFrameworkCore;
using SocialMediaApplicationAPI.Data;
using SocialMediaApplicationAPI.Data.Entities;
using SocialMediaApplicationAPI.Dtos;
using System.ComponentModel.Design;

namespace SocialMediaApplicationAPI.Services;


public class CommentService : ICommentService
{

    private readonly AppDbContext _dbContext;
    public CommentService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<List<CommentDto>> GetCommentByPostIdAsync(Guid postId)
    {
        List<CommentDto> commentDtos = new List<CommentDto>();
        return commentDtos;
    }
    public async Task<CreateCommentResponse> AddCommentAsync(CreateCommentRequest req)
    {
        Post? post = await _dbContext.Posts.FirstOrDefaultAsync(p => p.Id == req.PostId);
        bool UserExist = await _dbContext.Users.AnyAsync(U => U.Id == req.AuthorId);
        if (post == null || !UserExist) return
             new CreateCommentResponse(CommentId: Guid.Empty, ErrorCode: "-1", ErrorMessage: "Post Or Author Id does Not Exist");

        Comment comment = new Comment();
        comment.Content = req.Content;
        comment.PostId = req.PostId;
        comment.AuthorId = req.AuthorId;
        _dbContext.Comments.Add(comment);
        Notification notification = new Notification
        {
            UserId = post.AuthorId,
            CreatorId = req.AuthorId,
            TypeId = "C",
            Read = false,
            PostId = post.Id,
            Comment = comment
        };
        _dbContext.Notifications.Add(notification);
        int res = await _dbContext.SaveChangesAsync();
        if (res == 0) return new CreateCommentResponse(CommentId: Guid.Empty,
        ErrorCode: "1",
        ErrorMessage: "Failed to create comment");
        else return new CreateCommentResponse(CommentId: comment.Id,
        ErrorCode: "0",
        ErrorMessage: "Comment created sucssefuly");
    }

    public async Task<int> DeleteCommentByIdAsync(Guid CommentId)
    {
       
        int res= await _dbContext.Comments
            .Where(c=>c.Id== CommentId)
            .ExecuteDeleteAsync();
        return res;
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApplicationAPI.Dtos;
using SocialMediaApplicationAPI.Services;
namespace SocialMediaApplicationAPI.Controllers
{
    [Route("SocialMediaApplicationAPI/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly ICommentService _commentService;
        private readonly IPostService _postService;

        public PostsController(ICommentService commentService, IPostService postService)
        {
            _commentService = commentService;
            _postService = postService;
        }
        [Route("CreatePost")]
        [HttpPost]
        public async Task<IActionResult> CreatePostAsync([FromBody] CreatePostsRequests _req)
        {

            var res = await _postService.CreatePostAsync(_req);
            return Ok(res);
        }


        [Route("UpdatePostById")]
        [HttpPost]
        public async Task<IActionResult> UpdatePostByIdAsync([FromBody] UpdatePostRequest _req)
        {
            var res = await _postService.UpdatePostByIdAsync(_req);
            return Ok(res);
        }

    }
}

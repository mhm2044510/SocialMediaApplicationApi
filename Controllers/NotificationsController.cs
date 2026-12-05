using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApplicationAPI.Dtos;
using SocialMediaApplicationAPI.Services;

namespace SocialMediaApplicationAPI.Controllers
{
    [Route("SocialMediaApplicationAPI/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private INotificationService _notificationService;
        private IFollowService _followService;
        private readonly ICommentService _commentService;

        public NotificationsController(
            INotificationService notificationService,
            IFollowService followService,
            ICommentService commentService
            )
        {
            _notificationService = notificationService;
            _followService = followService;
            _commentService = commentService;
        }
        [Route("GetNotificationsByUserId/{UserId}")]
        [HttpGet]
        public async Task<IActionResult> GetNotificationsByUserIdAsync(Guid UserId)
        {

            var res = await _notificationService.GetNotificationsByUserIdAsync(UserId);
            return Ok(res);
        }
        [Route("AcceptFollowerByUserId")]
        [HttpPost]
        public async Task<IActionResult> AcceptFollowerByUserIdAsync(AcceptFollowerRequest request)
        {

            var res = await _followService.ToggleFlowAsync(request.FollowerId, request.UserId);
            return Ok(res);

        }
        [Route("AddComment")]
        [HttpPost]
        public async Task<IActionResult> AddCommentAsync(CreateCommentRequest req)
        {
            var res = await _commentService.AddCommentAsync(req);
            return Ok(res);
        }
        [Route("DeletCommentById/{id}")]
        [HttpGet]
        public  async Task<IActionResult> DeletCommentByIdAsync(Guid id)
        {
            int res = await _commentService.DeleteCommentByIdAsync(id);
            return Ok(res);
        }
    }
}

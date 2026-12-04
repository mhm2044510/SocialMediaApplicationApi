using Microsoft.AspNetCore.Mvc;
using SocialMediaApplicationAPI.Dtos;
using SocialMediaApplicationAPI.Services;

namespace SocialMediaApplicationAPI.Controllers
{
    [Route("SocialMediaApplicationAPI/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {

        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }
        [Route("GetUserByUserName/{username}")]
        [HttpGet]
        public async Task<IActionResult> GetByUsernameAsync(string username)
        {

            var res = await _userService.GetByUsernameAsync(username);
            if (res == null) return Ok(new { error = 1, message = "user not found" });
            else return Ok(res);
        }
        [Route("CreateUser")]
        [HttpPost]
        public async Task<IActionResult> CreateUserAsync([FromBody] CreateUserRequest _req)
        {
            var res = await _userService.CreateUserAsync(_req);
            return Ok(res);
        }
        [Route("GetAllUsers")]
        [HttpGet]
        public async Task<IActionResult> GetAllUsersAsync()
        {
            var res = await _userService.GetAllUsersAsync();
            return Ok(res);
        }
    }
}

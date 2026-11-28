using Microsoft.EntityFrameworkCore;
using SocialMediaApplicationAPI.Data;
using SocialMediaApplicationAPI.Dtos;
using System.Linq;
namespace SocialMediaApplicationAPI.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _dbContext;
        public UserService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<string> CreateUserAsync(CreateUserRequest req)
        {
            return "User";
        }

        public async Task<UserDto?> GetByUsernameAsync(string username)
        {
            var user = await _dbContext.Users
                .Where(u => u.UserName == username)
                .Select(u => new UserDto(
                    u.Id.ToString(),
                    u.UserName,
                    u.Name,
                    u.Bio,
                    u.Image,
                    u.FollowFollowers.Count(),
                    u.FollowFollowings.Count(),
                    u.Posts.Count()
                ))
                .FirstOrDefaultAsync();

            return user;
        }

        public async Task<List<UserDto>> SearchAsync(string term)
        {
            throw new NotImplementedException();
        }
    }
}
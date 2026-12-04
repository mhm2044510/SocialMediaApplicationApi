using Microsoft.EntityFrameworkCore;
using SocialMediaApplicationAPI.Data;
using SocialMediaApplicationAPI.Dtos;
using SocialMediaApplicationAPI.Data.Entities;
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
        public async Task<CreateUserResponse> CreateUserAsync(CreateUserRequest req)
        {

            User user = new User
            {
                UserName = req.Username,
                Name = req.Name,
                Email = req.Email,
                ClerkId = req.ClerkId,
            };
            try
            {
                _dbContext.Users.Add(user);
                int result = await _dbContext.SaveChangesAsync();
                if (result > 0)
                {
                    return new CreateUserResponse
                    (
                      UserId: user.Id.ToString(),
                      ErrorCode: "0",
                      ErrorMessage: "user created successfully"
                    );
                }
                else
                {
                    return new CreateUserResponse
                     (
                       UserId: "",
                       ErrorCode: "1",
                       ErrorMessage: "Failed to insert user"
                     );
                }
            }
            catch (Exception ex)
            {
                return new CreateUserResponse
                   (
                     UserId: "",
                     ErrorCode: "2",
                     ErrorMessage: "data base exception"
                   );
            }
        }

        public async Task<UserDto> GetByUsernameAsync(string username)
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
        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _dbContext.Users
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
                .ToListAsync();
            return users;
        }
    }
}
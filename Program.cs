using Microsoft.EntityFrameworkCore;
using SocialMediaApplicationAPI.Data;
using SocialMediaApplicationAPI.Services;
namespace SocialMediaApplicationAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped<ICommentService,CommentService>();
            builder.Services.AddScoped<IPostService, PostService>();    
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IFollowService, FollowService>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

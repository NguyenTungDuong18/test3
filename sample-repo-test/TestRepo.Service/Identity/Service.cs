using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TetPee.Repository;
using TetPee.Service.JwtService;

namespace TetPee.Service.Identity;

public class Service : IService
{
    private readonly AppDbContext _dbContext;
    private readonly JwtService.IService jwtService;
    private readonly JwtOptions jwtOptions = new();

    public Service(AppDbContext dbContext, JwtService.IService jwtService, IConfiguration configuration)
    {
        _dbContext = dbContext;
        this.jwtService = jwtService;
        configuration.GetSection(nameof(JwtOptions)).Bind(jwtOptions);
    }


    public async Task<Response.IdentityResponse> Login(string email, string password)
    {
        var ExistUser = await _dbContext.users.Where(x => x.email == email).FirstOrDefaultAsync();
        if (ExistUser == null)
        {
            throw new Exception("User not found");
        }

        if (ExistUser.password != password)
        {
            throw new Exception("Incorrect password");
        }

        var claims = new List<Claim>()
        {
            new Claim("UserId", ExistUser.Id.ToString()),
            new Claim("Email", ExistUser.email),
            new Claim("Password", ExistUser.password),
            new Claim("Role", ExistUser.role),
            new Claim(ClaimTypes.Role, ExistUser.role),
            new Claim(ClaimTypes.Expired, DateTimeOffset.UtcNow.AddMinutes(jwtOptions.ExpireMinutes).ToString()),
        };

        var token = jwtService.GenerateAccessToken(claims);

        var result = new Response.IdentityResponse()
        {
            access_token = token,
        };
        return result;
    }
}
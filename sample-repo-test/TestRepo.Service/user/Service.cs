using Microsoft.EntityFrameworkCore;
using TetPee.Repository;
using TetPee.Repository.Entitties;

namespace TetPee.Service.user;

public class Service : IService
{
    private readonly AppDbContext _dbContext;
    public Service(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<string> CreateUser(Request.CreateUserRequest request)
    {
        var ExistedUser = await _dbContext.users.Where(x => x.email == request.email).FirstOrDefaultAsync();
        if (ExistedUser != null)
        {
            throw new Exception("User already exists");
        }

        var newUser = new users()
        {
            email = request.email,
            password = request.password,
            role = "User",
        };
        
        _dbContext.users.Add(newUser);
        int check = await _dbContext.SaveChangesAsync();
        if (check > 0)
        {
            return "success";
            
        }
        return "fail";
    }
}
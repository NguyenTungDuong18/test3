namespace TetPee.Service.user;

public interface IService
{
    public Task<string> CreateUser(Request.CreateUserRequest request);
}
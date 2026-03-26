using Microsoft.AspNetCore.Mvc;
using TetPee.Service.user;

namespace TestRepo.Api.Controller;

[ApiController]
[Route("[controller]")]
public class UserController:ControllerBase
{

    private readonly IService _userService;
    public UserController(IService userService)
    {
        _userService = userService;
    }
    [HttpPost(template: "")]
    public async Task<IActionResult> CreateUser([FromBody]Request.CreateUserRequest request)
    {
        var result = await _userService.CreateUser(request);
        return Ok(result);
    }
}
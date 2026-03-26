using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestRepo.Api.Extensions;
using TetPee.Service.seller;

namespace TestRepo.Api.Controller;

[ApiController]
[Route("[controller]")]
public class SellerController:ControllerBase
{
    private readonly IService _sellerService;
    public SellerController(IService sellerService)
    {
        _sellerService = sellerService;
    }

    [HttpPost(template: "")]
    public async Task<IActionResult> CreateSeller([FromBody] Request.CreateSellerRequest request)
    {
        var result = await _sellerService.CreateSeller(request);
        return Ok(result);
    }

    [HttpPut(template: "")]
    public async Task<IActionResult> UpdateSeller(Guid userId, [FromBody] Request.UpdateSellerRequest request)
    {
        var result = await _sellerService.UpdateSeller(userId, request);
        return Ok(result);
    }

    [Authorize(Policy = JwtExtensions.AdminPolicy)]
    [HttpDelete(template: "")]
    public async Task<IActionResult> DeleteSeller(Guid userId)
    {
        var result = await _sellerService.DeleteSeller(userId);
        return Ok(result);
    }
}
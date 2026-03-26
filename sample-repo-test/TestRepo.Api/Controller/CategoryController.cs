using Microsoft.AspNetCore.Mvc;
using TetPee.Service.category;

namespace TestRepo.Api.Controller;

[ApiController]
[Route("[controller]")]
public class CategoryController:ControllerBase
{
    private readonly IService _categoryService;
    public CategoryController(IService categoryService)
    {
        _categoryService = categoryService;
        
    }

    [HttpPost(template: "")]
    public async Task<IActionResult> CreateCate([FromBody]Request.CreateCategoryRequest request)
    {
        var result = await _categoryService.CreateCategory(request);
        
        return Ok(result);
    }

    [HttpGet(template: "")]
    public async Task<IActionResult> GetAllCategories(string? searchTerm, int pageIndex = 1, int pageSize = 10)
    {
        var list = await _categoryService.GetAllCategories(searchTerm, pageIndex, pageSize);
        return Ok(list);
    }
}
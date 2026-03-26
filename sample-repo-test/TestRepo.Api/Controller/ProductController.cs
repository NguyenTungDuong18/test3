using Microsoft.AspNetCore.Mvc;
using TetPee.Service.product;

namespace TestRepo.Api.Controller;

[ApiController]
[Route("[controller]")]
public class ProductController:ControllerBase
{
    private readonly IService _prodcutservice;

    public ProductController(IService prodcutservice)
    {
        _prodcutservice = prodcutservice;
    }
}
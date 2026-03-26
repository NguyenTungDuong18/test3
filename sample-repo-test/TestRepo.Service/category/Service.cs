using Microsoft.EntityFrameworkCore;
using TetPee.Repository;

namespace TetPee.Service.category;

public class Service : IService
{
    
    private readonly AppDbContext _dbContext;
    public Service(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<string> CreateCategory(Request.CreateCategoryRequest request)
    {
        var query = _dbContext.categories.Where(x => x.name == request.CategoryName);

        

        if (request.ParentID != null)
        {
            query = query.Where(x => x.parentCategoryId == request.ParentID);
        }

        var CategoryExist  = await query.AnyAsync();
            
        if (CategoryExist)
        {
            throw new Exception("Category already exist");
        }
        
        
        var newCate = new Repository.Entitties.category()
        {
            name = request.CategoryName,
            parentCategoryId =  request.ParentID,
        };
        
        _dbContext.Add(newCate);
         await _dbContext.SaveChangesAsync();
        
        return "Category created successfully";
    }

    public async Task<Base.Response.Page<Response.GetAllCategoryResponse>> GetAllCategories(string? searchTerm, int pageIndex, int pageSize)
    {
        var query = _dbContext.categories.Where(x => true);

        if (searchTerm != null)
        {
            query = query.Where(x => x.name.Contains(searchTerm));
        }
        
        query = query.OrderBy(x => x.name);
        
        query = query.Skip((pageIndex - 1) * pageSize).Take(pageSize);
        
        var selectedQuery = query.Select(x =>new Response.GetAllCategoryResponse()
        {
            CategoryName =  x.name,
            CategoryID = x.Id,
        });
        
        var resultQuery = await selectedQuery.ToListAsync();
        var totalCount = resultQuery.Count();

        var result = new Base.Response.Page<Response.GetAllCategoryResponse>()
        {
            Items = resultQuery,
            PageIndex = pageIndex,
            PageSize = pageSize,
            TotalPages = totalCount,
        };
        
        return result;
    }

    public async Task<Base.Response.Page<Response.GetChildCategoryByIdResponse>> GetAllChildCategories(Guid ParentID, int pageIndex, int pageSize)
    {
        var query = _dbContext.categories.Where(x => x.parentCategoryId == ParentID);
        var selectedQuery = query.Select(x => new Response.GetChildCategoryByIdResponse
        {
            CategoryName = x.name,
            CategoryID = x.Id,
        });

        var resultList =await selectedQuery.ToListAsync();
        var totalCount = resultList.Count();
        var result = new Base.Response.Page<Response.GetChildCategoryByIdResponse>()
        {
            Items = resultList,
            PageIndex = pageIndex,
            PageSize = pageSize,
            TotalPages = totalCount,
        };
        
        
        return result;
    }
}
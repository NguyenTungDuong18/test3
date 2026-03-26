namespace TetPee.Service.category;

public interface IService
{
    public Task<string> CreateCategory(Request.CreateCategoryRequest request);
    
    public Task<Base.Response.Page<Response.GetAllCategoryResponse>> GetAllCategories(string? searchTerm, int pageIndex, int pageSize);
    
    public Task<Base.Response.Page<Response.GetChildCategoryByIdResponse>> GetAllChildCategories(Guid ParentID, int pageIndex, int pageSize);
}
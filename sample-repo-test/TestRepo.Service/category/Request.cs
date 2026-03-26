namespace TetPee.Service.category;

public class Request
{
    public class CreateCategoryRequest
    {
        public required string CategoryName { get; set; }
        public Guid? ParentID { get; set; }
        
    }
}
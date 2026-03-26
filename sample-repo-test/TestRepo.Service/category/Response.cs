namespace TetPee.Service.category;

public class Response
{
    public class GetAllCategoryResponse
    {
        public Guid CategoryID { get; set; }
        public string CategoryName { get; set; }
    }

    public class GetChildCategoryByIdResponse:Response.GetAllCategoryResponse
    {
      
    }
}
using TetPee.Repository.Entitties;

namespace TetPee.Service.seller;

public class Request
{
    public class CreateSellerRequest : user.Request.CreateUserRequest
    {
        public string tax_code { get; set; }
        
        public string company_name { get; set; }
        
        public string company_address { get; set; }
    }
    
    public class UpdateSellerRequest : CreateSellerRequest
    {
        
    }
}
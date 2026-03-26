namespace TetPee.Service.seller;

public interface IService
{
    public Task<string> CreateSeller(Request.CreateSellerRequest request);
    
    public Task<string> UpdateSeller(Guid userID,Request.UpdateSellerRequest request);
    
    public Task<string> DeleteSeller(Guid userID);
}
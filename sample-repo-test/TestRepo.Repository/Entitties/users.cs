using TetPee.Repository.Abtraction;

namespace TetPee.Repository.Entitties;

public class users:BaseEntity<Guid>, IAuditable
{
    public string password { get; set; }
    
    public string email { get; set; }
    
    public string role { get; set; }
    
    public sellers? seller { get; set; }
    
    public Guid? sellerId { get; set; }
    
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
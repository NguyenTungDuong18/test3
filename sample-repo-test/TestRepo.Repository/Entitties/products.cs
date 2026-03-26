using TetPee.Repository.Abtraction;

namespace TetPee.Repository.Entitties;

public class products:BaseEntity<Guid>, IAuditable
{
    public string name { get; set; }
    
    public decimal price { get; set; }
    
    public sellers? seller { get; set; }
    public Guid? userId { get; set; }
    
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
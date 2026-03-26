using TetPee.Repository.Abtraction;

namespace TetPee.Repository.Entitties;

public class sellers:BaseEntity<Guid>, IAuditable
{
    public string tax_code { get; set; }
    
    public string company_name { get; set; }
    
    public string company_address { get; set; }
    
    public users user { get; set; }
    
    public Guid userId { get; set; }
    
    public ICollection<products>? products { get; set; } = new List<products>();
    
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
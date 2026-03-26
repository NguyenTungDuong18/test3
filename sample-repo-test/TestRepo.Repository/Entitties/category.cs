using TetPee.Repository.Abtraction;

namespace TetPee.Repository.Entitties;

public class category:BaseEntity<Guid>, IAuditable
{
    public string name { get; set; }
    
    public category? ParentCate { get; set; }
    
    public Guid? parentCategoryId { get; set; }
    
    public ICollection<category>? childCategories { get; set; } = new List<category>();
    
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
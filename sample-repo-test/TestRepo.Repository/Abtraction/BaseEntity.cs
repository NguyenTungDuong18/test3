namespace TetPee.Repository.Abtraction;

public abstract class BaseEntity <Tkey>
{
    public Tkey Id { get; set; }
    public Boolean isDeleted { get; set; }
}
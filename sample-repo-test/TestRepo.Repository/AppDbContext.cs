using Microsoft.EntityFrameworkCore;
using TetPee.Repository.Entitties;

namespace TetPee.Repository;

public class AppDbContext : DbContext
{
    
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    // public DbSet<User> Users { get; set; }
    
    public DbSet<users> users { get; set; }
    
    public DbSet<products> products { get; set; }
    
    public DbSet<sellers> sellers { get; set; }
    
    public DbSet<category> categories { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<users>(builder =>
        {
            builder.Property(x => x.password).IsRequired();
            builder.Property(x => x.email).IsRequired();
            builder.HasIndex(x => x.email).IsUnique();
            builder.Property(x => x.role).IsRequired().HasDefaultValue("User");
            
            builder.HasOne(u => u.seller).WithOne(s => s.user).HasForeignKey<sellers>(s => s.userId).OnDelete(DeleteBehavior.Cascade);
        });


        modelBuilder.Entity<sellers>(builder =>
        {
            builder.Property(x => x.tax_code).IsRequired();
            builder.Property(x => x.company_address).IsRequired();
            builder.Property(x => x.company_name).IsRequired();
            
            builder.HasMany(s => s.products).WithOne(s => s.seller).HasForeignKey(s => s.userId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<products>(builder =>
        {
            builder.Property(x => x.price).IsRequired();
            builder.Property(x => x.name).IsRequired();


        });

        modelBuilder.Entity<category>(builder =>
        {
            builder.Property(x => x.name).IsRequired();
            
            builder.HasMany(p => p.childCategories).WithOne(p => p.ParentCate)
                .HasForeignKey(f => f.parentCategoryId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
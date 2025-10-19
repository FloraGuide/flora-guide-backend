using Microsoft.EntityFrameworkCore;
using FloraGuide.API.Models.Entities;

namespace FloraGuide.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<PlantIdentification> PlantIdentifications { get; set; }
    public DbSet<Favorite> Favorites { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.FirebaseUid).IsUnique();

            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.FirebaseUid).IsRequired().HasMaxLength(128);
        });

        modelBuilder.Entity<PlantIdentification>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.UserId).HasDatabaseName("idx_plantident_user");
            entity.HasIndex(e => e.IdentifiedAt).HasDatabaseName("idx_plantident_date");
            entity.HasIndex(e => e.PlantName).HasDatabaseName("idx_plantident_name");

            entity.Property(e => e.ScientificName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.PlantName).HasMaxLength(200);
            entity.Property(e => e.Category).HasMaxLength(200);
            entity.Property(e => e.Probability).HasColumnType("decimal(5,2)");

            entity.HasOne(e => e.User)
                .WithMany(u => u.PlantIdentifications)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.UserId).HasDatabaseName("idx_favorites_user");
            entity.HasIndex(e => new { e.UserId, e.PlantIdentificationId }).IsUnique();

            entity.HasOne(e => e.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.PlantIdentification)
                .WithMany(p => p.Favorites)
                .HasForeignKey(e => e.PlantIdentificationId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
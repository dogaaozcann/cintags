using Microsoft.EntityFrameworkCore;
using Cintags.API.Models;
using Cintags.Api.Models;

namespace Cintags.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Film> Films { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<FilmTag> FilmTags { get; set; }
        public DbSet<ReviewLike> ReviewLikes { get; set; }
        public DbSet<ReviewTag> ReviewTags { get; set; } // NEW

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User Configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.UserId);
                entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
                entity.HasIndex(u => u.Username).IsUnique();
                entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(u => u.LastName).IsRequired().HasMaxLength(50);
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // Film Configuration
            modelBuilder.Entity<Film>(entity =>
            {
                entity.HasKey(f => f.FilmId);
                entity.Property(f => f.Title).IsRequired().HasMaxLength(200);
                entity.Property(f => f.Description).HasMaxLength(2000);
                entity.Property(f => f.Genre).HasMaxLength(100);
                entity.Property(f => f.FilmType).HasMaxLength(50);
                entity.Property(f => f.PosterUrl).HasMaxLength(500);
                entity.Property(f => f.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasIndex(f => f.Title);
            });

            // Review Configuration
            modelBuilder.Entity<Review>(entity =>
            {
                entity.HasKey(r => r.ReviewId);
                entity.Property(r => r.Rating).IsRequired();
                entity.Property(r => r.ReviewText).HasMaxLength(5000);
                entity.Property(r => r.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(r => r.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                // One review per user per film
                entity.HasIndex(r => new { r.UserId, r.FilmId }).IsUnique();

                // Foreign keys
                entity.HasOne<User>()
                      .WithMany()
                      .HasForeignKey(r => r.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<Film>()
                      .WithMany()
                      .HasForeignKey(r => r.FilmId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Tag Configuration
            modelBuilder.Entity<Tag>(entity =>
            {
                entity.HasKey(t => t.TagId);
                entity.Property(t => t.TagName).IsRequired().HasMaxLength(50);
                entity.HasIndex(t => t.TagName).IsUnique();
                entity.Property(t => t.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // FilmTag Configuration (Many-to-Many)
            modelBuilder.Entity<FilmTag>(entity =>
            {
                entity.HasKey(ft => ft.FilmTagId);
                
                entity.HasOne(ft => ft.Film)
                      .WithMany(f => f.FilmTag)
                      .HasForeignKey(ft => ft.FilmId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ft => ft.Tag)
                      .WithMany(t => t.FilmTags)
                      .HasForeignKey(ft => ft.TagId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(ft => new { ft.FilmId, ft.TagId }).IsUnique();
            });

            // ReviewLike Configuration
            modelBuilder.Entity<ReviewLike>(entity =>
            {
                entity.HasKey(rl => rl.ReviewLikeId);
                
                entity.HasOne<Review>()
                      .WithMany()
                      .HasForeignKey(rl => rl.ReviewId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<User>()
                      .WithMany()
                      .HasForeignKey(rl => rl.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(rl => new { rl.ReviewId, rl.UserId }).IsUnique();
            });

            // ReviewTag Configuration (NEW - Many-to-Many)
            modelBuilder.Entity<ReviewTag>(entity =>
            {
                entity.HasKey(rt => rt.ReviewTagId);
                
                entity.HasOne(rt => rt.Review)
                      .WithMany()
                      .HasForeignKey(rt => rt.ReviewId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(rt => rt.Tag)
                      .WithMany()
                      .HasForeignKey(rt => rt.TagId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(rt => new { rt.ReviewId, rt.TagId }).IsUnique();
            });
        }
    }
}
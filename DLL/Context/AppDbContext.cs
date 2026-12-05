using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DLL.Context;

public class AppDbContext : IdentityDbContext<User>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Film> Films { get; set; }
    public DbSet<FilmSession> FilmSessions { get; set; }
    public DbSet<FilmSuggestion> FilmSuggestions { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasMany(u => u.Comments)
            .WithOne(c => c.User)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

            e.HasMany(u => u.FilmSuggestions)
            .WithOne(fs => fs.User)
            .HasForeignKey(fs => fs.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Film>(e =>
        {
            e.HasKey(f => f.Id);

            e.HasMany(f => f.Comments)
            .WithOne(c => c.Film)
            .HasForeignKey(c => c.FilmId)
            .OnDelete(DeleteBehavior.Cascade);

            e.HasMany(f => f.FilmSessions)
            .WithOne(fs => fs.Film)
            .HasForeignKey(fs => fs.FilmId)
            .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FilmSession>(e => e.HasKey(fs => fs.Id));

        modelBuilder.Entity<Comment>(e => e.HasKey(c => c.Id));

        modelBuilder.Entity<FilmSuggestion>(e =>
        {
            e.HasKey(fs => fs.Id);

            e.HasOne(fs => fs.User)
            .WithMany(u => u.FilmSuggestions)
            .HasForeignKey(fs => fs.UserId);
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.HasIndex(rt => rt.TokenHash).IsUnique();

            e.HasOne(rt => rt.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UserId);
        });
    }
}

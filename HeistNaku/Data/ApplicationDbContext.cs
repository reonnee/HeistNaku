using HeistNaku.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HeistNaku.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<GameRun> GameRuns => Set<GameRun>();

    protected override void OnModelCreating(
        ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<GameRun>()
            .HasOne(g => g.User)
            .WithMany(u => u.GameRuns)
            .HasForeignKey(g => g.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<GameRun>()
            .HasIndex(g => g.Score);

        builder.Entity<GameRun>()
            .HasIndex(g => g.UserId);
    }
}
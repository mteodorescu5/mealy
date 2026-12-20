using Mealy.Models;
using Microsoft.EntityFrameworkCore;

namespace Mealy.Data;

public class MealyDbContext : DbContext
{
    public MealyDbContext(DbContextOptions<MealyDbContext> options)
        : base(options)
    {
    }

    public DbSet<Meal> Meals => Set<Meal>();

    public DbSet<MealRating> MealRatings => Set<MealRating>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Meal>()
            .HasMany(m => m.Ratings)
            .WithOne(r => r.Meal)
            .HasForeignKey(r => r.MealId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MealRating>()
            .HasCheckConstraint(
                "CK_MealRating_Rating",
                "\"Rating\" >= 1 AND \"Rating\" <= 5");
    }
}
using Microsoft.EntityFrameworkCore;
using WeightAndNutritionTracker.Core.Models;

namespace WeightAndNutritionTracker.Data.Context;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<WeightObservation> WeightObservations { get; set; }
    public DbSet<MacronutrientData> MacronutrientData { get; set; }
    public DbSet<BlotterEntry> BlotterEntries { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.Property(e => e.CreatedDate).IsRequired();
        });

        // Configure WeightObservation
        modelBuilder.Entity<WeightObservation>(entity =>
        {
            entity.HasKey(e => e.ObservationId);
            entity.Property(e => e.ObservedAt).IsRequired();
            entity.Property(e => e.Weight).IsRequired().HasPrecision(5, 2);
            entity.Property(e => e.BodyFatPercentage).HasPrecision(5, 2);
            entity.Property(e => e.TotalBodyWaterPercentage).HasPrecision(5, 2);
            entity.Property(e => e.MusclePercentage).HasPrecision(5, 2);
            entity.Property(e => e.BoneWeightKg).HasPrecision(5, 3);
            entity.Property(e => e.BasalCalories);
            entity.Property(e => e.BMI).HasPrecision(4, 1);            
            entity.Property(e => e.Notes).HasMaxLength(500);
            
            entity.HasOne(e => e.User)
                .WithMany(u => u.WeightObservations)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasIndex(e => new { e.UserId, e.ObservedAt  });
        });

        // Configure MacronutrientData
        modelBuilder.Entity<MacronutrientData>(entity =>
        {
            entity.HasKey(e => e.FoodItemId);
            entity.Property(e => e.FoodName).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.FoodName).IsUnique();
            
            entity.Property(e => e.ServingSizeGrams).IsRequired().HasPrecision(7, 2);
            entity.Property(e => e.CaloriesPerServing).IsRequired().HasPrecision(7, 2);
            entity.Property(e => e.FatPerServing).IsRequired().HasPrecision(5, 2);
            entity.Property(e => e.SaturatedFatPerServing).IsRequired().HasPrecision(5, 2);
            entity.Property(e => e.CarbsPerServing).IsRequired().HasPrecision(5, 2);
            entity.Property(e => e.SugarPerServing).IsRequired().HasPrecision(5, 2);
            entity.Property(e => e.ProteinPerServing).IsRequired().HasPrecision(5, 2);
            entity.Property(e => e.SaltPerServing).IsRequired().HasPrecision(5, 2);
            entity.Property(e => e.FruitVegPerServing ).IsRequired().HasPrecision(5, 2);
            entity.Property(e => e.AlcoholPerServingMl).IsRequired().HasPrecision(7, 2); 
            });

        // Configure BlotterEntry
        modelBuilder.Entity<BlotterEntry>(entity =>
        {
            entity.HasKey(e => e.EntryId);
            entity.Property(e => e.Date).IsRequired();
            entity.Property(e => e.AmountGrams).IsRequired().HasPrecision(7, 2);
            entity.Property(e => e.SortOrder).IsRequired();
            entity.Property(e => e.ShowDividerAfter).IsRequired();            
            
            entity.HasOne(e => e.User)
                .WithMany(u => u.BlotterEntries)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(e => e.FoodItem)
                .WithMany(f => f.BlotterEntries)
                .HasForeignKey(e => e.FoodItemId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => new { e.UserId, e.Date, e.SortOrder });
            
            // Ignore calculated properties (they're not stored in DB)
            entity.Ignore(e => e.CalculatedCalories);
            entity.Ignore(e => e.CalculatedFat);
            entity.Ignore(e => e.CalculatedSaturatedFat);
            entity.Ignore(e => e.CalculatedCarbs);
            entity.Ignore(e => e.CalculatedSugar);
            entity.Ignore(e => e.CalculatedProtein);
            entity.Ignore(e => e.CalculatedSalt);
            entity.Ignore(e => e.CalculatedFibre);
            entity.Ignore(e => e.CalculatedFruitVeg); 
            entity.Ignore(e => e.CalculatedAlcoholMl);
        });
    }
}
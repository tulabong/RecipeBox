using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Models;

namespace RecipeBox.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Recipe> Recipes { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Comment> Comments { get; set; }

    public DbSet<Tag> Tags { get; set; }

    public DbSet<RecipeTag> RecipeTags { get; set; }

    public DbSet<RecipeVote> RecipeVotes { get; set; }

    public DbSet<Collection> Collections { get; set; }

    public DbSet<CollectionRecipe> RecipeCollections { get; set; }

    public DbSet<MealPlanEntry> MealPlanEntries { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        //Recipe -> User
        builder.Entity<Recipe>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        //Recipe -> Category
        builder.Entity<Recipe>()
            .HasOne(r => r.Category)
            .WithMany(c => c.Recipes)
            .HasForeignKey(r => r.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        //Constrangere Tag
        builder.Entity<Tag>(entity =>
        {
            entity.HasIndex(t => t.Name)
            .IsUnique();
        });

        //Recipe <-> Tag
        builder.Entity<RecipeTag>()
            .HasKey(rt => new { rt.RecipeId, rt.TagId });

        builder.Entity<RecipeTag>()
            .HasOne(rt => rt.Recipe)
            .WithMany(r => r.RecipeTags)
            .HasForeignKey(rt => rt.RecipeId);

        builder.Entity<RecipeTag>()
            .HasOne(rt => rt.Tag)
            .WithMany(t => t.RecipeTags)
            .HasForeignKey(rt => rt.TagId);

        // Recipe <-> User (Voturi)
        builder.Entity<RecipeVote>()
            .HasKey(rv => new { rv.RecipeId, rv.UserId });

        builder.Entity<RecipeVote>()
            .HasOne(rv => rv.Recipe)
            .WithMany(r => r.RecipeVotes)
            .HasForeignKey(rv => rv.RecipeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<RecipeVote>()
            .HasOne(rv => rv.User)
            .WithMany()
            .HasForeignKey(rv => rv.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Comment -> Recipe
        builder.Entity<Comment>()
            .HasOne(c => c.Recipe)
            .WithMany(r => r.Comments)
            .HasForeignKey(c => c.RecipeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Comment -> User
        builder.Entity<Comment>()
            .HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Collection -> User
        builder.Entity<Collection>()
            .HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Collection <-> Recipe
        builder.Entity<CollectionRecipe>()
            .HasKey(cr => new { cr.CollectionId, cr.RecipeId });

        builder.Entity<CollectionRecipe>()
            .HasOne(cr => cr.Collection)
            .WithMany(c => c.CollectionRecipes)
            .HasForeignKey(cr => cr.CollectionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CollectionRecipe>()
            .HasOne(cr => cr.Recipe)
            .WithMany(r => r.CollectionRecipes)
            .HasForeignKey(cr => cr.RecipeId)
            .OnDelete(DeleteBehavior.Cascade);

        // MealPlanEntry -> User / Recipe (o singura reteta per masa / zi / user)
        builder.Entity<MealPlanEntry>()
            .HasIndex(mp => new { mp.UserId, mp.DayOfWeek, mp.MealType })
            .IsUnique();

        builder.Entity<MealPlanEntry>()
            .HasOne(mp => mp.Recipe)
            .WithMany(r => r.MealPlanEntries)
            .HasForeignKey(mp => mp.RecipeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<MealPlanEntry>()
            .HasOne(mp => mp.User)
            .WithMany()
            .HasForeignKey(mp => mp.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

}
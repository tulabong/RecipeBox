using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using RecipeBox.Data;

namespace RecipeBox.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new ApplicationDbContext(
            serviceProvider.GetRequiredService
            <DbContextOptions<ApplicationDbContext>>()))
        {
            if (context.Roles.Any())
            {
                return;
            }

            // CREAREA ROLURILOR ÎN BD
            context.Roles.AddRange(
                new IdentityRole { Id = "10fab763-ed99-4a59-8559-e90cc41eae50", Name = "Admin", NormalizedName = "Admin".ToUpper() },
                new IdentityRole { Id = "10fab763-ed99-4a59-8559-e90cc41eae51", Name = "User", NormalizedName = "User".ToUpper() }
            );

            // parolele sunt de tip hash
            var hasher = new PasswordHasher<ApplicationUser>();

            // CREAREA USERILOR ÎN BD
            context.Users.AddRange(
                new ApplicationUser
                {
                    Id = "5787530a-005b-449c-b6df-42be1a3db8f0", // primary key
                    UserName = "admin@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "ADMIN@TEST.COM",
                    Email = "admin@test.com",
                    NormalizedUserName = "ADMIN@TEST.COM",
                    PasswordHash = hasher.HashPassword(null!, "Admin1!")
                },
                new ApplicationUser
                {
                    Id = "5787530a-005b-449c-b6df-42be1a3db8f1", 
                    UserName = "user@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "USER@TEST.COM",
                    Email = "user@test.com",
                    NormalizedUserName = "USER@TEST.COM",
                    PasswordHash = hasher.HashPassword(null!, "User1!")
                },
                new ApplicationUser
                {
                    Id = "5787530a-005b-449c-b6df-42be1a3db8f2",
                    UserName = "ivan@test.com",
                    FirstName = "Luca",
                    LastName = "Ivan",
                    EmailConfirmed = true,
                    NormalizedEmail = "IVAN@TEST.COM",
                    Email = "ivan@test.com",
                    NormalizedUserName = "IVAN@TEST.COM",
                    PasswordHash = hasher.HashPassword(null!, "Ivan1!")
                },
                new ApplicationUser
                {
                    Id = "5787530a-005b-449c-b6df-42be1a3db8f3",
                    UserName = "cranta@test.com",
                    FirstName = "Alexa",
                    LastName = "Cranta",
                    EmailConfirmed = true,
                    NormalizedEmail = "CRANTA@TEST.COM",
                    Email = "cranta@test.com",
                    NormalizedUserName = "CRANTA@TEST.COM",
                    PasswordHash = hasher.HashPassword(null!, "Cranta1!")
                },
                new ApplicationUser
                {
                    Id = "5787530a-005b-449c-b6df-42be1a3db8f4",
                    UserName = "nemtoi@test.com",
                    FirstName = "Andrei",
                    LastName = "Nemtoa",
                    EmailConfirmed = true,
                    NormalizedEmail = "NEMTOI@TEST.COM",
                    Email = "nemtoi@test.com",
                    NormalizedUserName = "NEMTOI@TEST.COM",
                    PasswordHash = hasher.HashPassword(null!, "Nemtoi1!")
                }
            );

            // ASOCIEREA USER-ROLE
            context.UserRoles.AddRange(
                new IdentityUserRole<string>
                {
                    RoleId = "10fab763-ed99-4a59-8559-e90cc41eae50",
                    UserId = "5787530a-005b-449c-b6df-42be1a3db8f0"

                },
                new IdentityUserRole<string>
                {
                    RoleId = "10fab763-ed99-4a59-8559-e90cc41eae51",
                    UserId = "5787530a-005b-449c-b6df-42be1a3db8f1"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "10fab763-ed99-4a59-8559-e90cc41eae51",
                    UserId = "5787530a-005b-449c-b6df-42be1a3db8f2"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "10fab763-ed99-4a59-8559-e90cc41eae51",
                    UserId = "5787530a-005b-449c-b6df-42be1a3db8f3"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "10fab763-ed99-4a59-8559-e90cc41eae51",
                    UserId = "5787530a-005b-449c-b6df-42be1a3db8f4"
                }
            );

            // CREAREA CATEGORIILOR ÎN BD
            var micDejun = new Category { Name = "Mic dejun" };
            var felPrincipal = new Category { Name = "Fel principal" };
            var desert = new Category { Name = "Desert" };

            // CREAREA TAG-URILOR
            var rapid = new Tag { Name = "rapid" };
            var vegetarian = new Tag { Name = "vegetarian" };
            var faraGluten = new Tag { Name = "fara gluten" };
            var dePost = new Tag { Name = "de post" };
            var festiv = new Tag { Name = "festiv" };
            var italian = new Tag { Name = "italian" };

            context.Categories.AddRange(micDejun, felPrincipal, desert);

            context.Tags.AddRange(rapid, vegetarian, faraGluten, dePost, festiv, italian);

            context.Recipes.AddRange(
                new Recipe
                {
                    UserId = "5787530a-005b-449c-b6df-42be1a3db8f4",
                    Title = "Clătite cu gem",
                    Description = "Amestecă ingredientele, coace clătitele în tigaie și umple-le cu gem.",
                    Ingredients = "200 g făină\n2 ouă\n300 ml lapte\n1 lingură zahăr\ngem după gust",
                    PrepTimeMinutes = 30,
                    Servings = 4,
                    Category = desert,
                    CreatedAt = DateTime.Now.AddDays(-10),
                    RecipeTags = new List<RecipeTag>
                    {
                        new RecipeTag { Tag = rapid }
                    }
                },
                new Recipe
                {
                    UserId = "5787530a-005b-449c-b6df-42be1a3db8f3",
                    Title = "Ciorbă de legume",
                    Description = "Taie legumele, fierbe-le în apă, acrește cu borș și adaugă leuștean.",
                    Ingredients = "2 morcovi\n1 ceapă\n2 cartofi\n1 ardei\n500 ml borș\nleuștean",
                    PrepTimeMinutes = 60,
                    Servings = 6,
                    Category = felPrincipal,
                    CreatedAt = DateTime.Now.AddDays(-7),
                    RecipeTags = new List<RecipeTag>
                    {
                        new RecipeTag { Tag = vegetarian },
                        new RecipeTag { Tag = dePost }
                    }
                },
                new Recipe
                {
                    UserId = "5787530a-005b-449c-b6df-42be1a3db8f2",
                    Title = "Tort de ciocolată",
                    Description = "Coace blatul, prepară crema de ciocolată și asamblează tortul.",
                    Ingredients = "200 g ciocolată\n4 ouă\n150 g zahăr\n100 g făină\n200 ml smântână",
                    PrepTimeMinutes = 90,
                    Servings = 8,
                    Category = desert,
                    CreatedAt = DateTime.Now.AddDays(-1),
                    RecipeTags = new List<RecipeTag>
                    {
                      
                    }
                },
                new Recipe
                {
                    UserId = "5787530a-005b-449c-b6df-42be1a3db8f1",
                    Title = "Paste carbonara",
                    Description = "Fierbe pastele, rumenește baconul și amestecă totul cu ouă și parmezan.",
                    Ingredients = "250 g spaghete\n100 g bacon\n2 ouă\n50 g parmezan\npiper",
                    PrepTimeMinutes = 25,
                    Servings = 2,
                    Category = felPrincipal,
                    CreatedAt = DateTime.Now.AddDays(-2),
                    RecipeTags = new List<RecipeTag>
                    {
                        new RecipeTag { Tag = rapid },
                        new RecipeTag { Tag = italian }
                    }
                },
                new Recipe
                {
                    UserId = "5787530a-005b-449c-b6df-42be1a3db8f3",
                    Title = "Omletă cu ciuperci",
                    Description = "Călește ciupercile, adaugă ouăle bătute și gătește la foc mic.",
                    Ingredients = "3 ouă\n150 g ciuperci\n1 lingură unt\nsare\npiper",
                    PrepTimeMinutes = 15,
                    Servings = 2,
                    Category = micDejun,
                    CreatedAt = DateTime.Now.AddDays(-4),
                    RecipeTags = new List<RecipeTag>
                    {
                        new RecipeTag { Tag = rapid }
                    }
                }
               );
            context.SaveChanges();

        }
    }
}

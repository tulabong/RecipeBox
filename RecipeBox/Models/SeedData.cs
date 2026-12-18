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
                    Id = "5787530a-005b-449c-b6df-42be1a3db8f1", // primary key
                    UserName = "user@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "USER@TEST.COM",
                    Email = "user@test.com",
                    NormalizedUserName = "USER@TEST.COM",
                    PasswordHash = hasher.HashPassword(null!, "User1!")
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
                }
            );

            // CREAREA CATEGORIILOR ÎN BD
            var micDejun = new Category { Name = "Mic dejun" };
            var felPrincipal = new Category { Name = "Fel principal" };
            var desert = new Category { Name = "Desert" };

            context.Categories.AddRange(micDejun, felPrincipal, desert);

            context.Recipes.AddRange(
                new Recipe
                {
                    Title = "Clătite cu gem",
                    Description = "Amestecă ingredientele, coace clătitele în tigaie și umple-le cu gem.",
                    Ingredients = "200 g făină\n2 ouă\n300 ml lapte\n1 lingură zahăr\ngem după gust",
                    PrepTimeMinutes = 30,
                    Servings = 4,
                    Category = desert,
                    CreatedAt = DateTime.Now.AddDays(-10)
                },
                new Recipe
                {
                    Title = "Ciorbă de legume",
                    Description = "Taie legumele, fierbe-le în apă, acrește cu borș și adaugă leuștean.",
                    Ingredients = "2 morcovi\n1 ceapă\n2 cartofi\n1 ardei\n500 ml borș\nleuștean",
                    PrepTimeMinutes = 60,
                    Servings = 6,
                    Category = felPrincipal,
                    CreatedAt = DateTime.Now.AddDays(-7)
                },
                new Recipe
                {
                    Title = "Tort de ciocolată",
                    Description = "Coace blatul, prepară crema de ciocolată și asamblează tortul.",
                    Ingredients = "200 g ciocolată\n4 ouă\n150 g zahăr\n100 g făină\n200 ml smântână",
                    PrepTimeMinutes = 90,
                    Servings = 8,
                    Category = desert,
                    CreatedAt = DateTime.Now.AddDays(-1)
                },
                new Recipe
                {
                    Title = "Paste carbonara",
                    Description = "Fierbe pastele, rumenește baconul și amestecă totul cu ouă și parmezan.",
                    Ingredients = "250 g spaghete\n100 g bacon\n2 ouă\n50 g parmezan\npiper",
                    PrepTimeMinutes = 25,
                    Servings = 2,
                    Category = felPrincipal,
                    CreatedAt = DateTime.Now.AddDays(-2)
                },
                new Recipe
                {
                    Title = "Omletă cu ciuperci",
                    Description = "Călește ciupercile, adaugă ouăle bătute și gătește la foc mic.",
                    Ingredients = "3 ouă\n150 g ciuperci\n1 lingură unt\nsare\npiper",
                    PrepTimeMinutes = 15,
                    Servings = 2,
                    Category = micDejun,
                    CreatedAt = DateTime.Now.AddDays(-4)
                }
               );
            context.SaveChanges();

        }
    }
}

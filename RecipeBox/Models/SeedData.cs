using RecipeBox.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
                return; // baza de date conține deja roluri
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

            context.SaveChanges();
        }
    }
}

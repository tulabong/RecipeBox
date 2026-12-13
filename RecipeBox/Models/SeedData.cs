using RecipeBox.Data;

namespace RecipeBox.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Dacă există deja rețete, nu mai adăugăm nimic.
            if (context.Recipes.Any())
            {
                return;
            }

            context.Recipes.AddRange(
                new Recipe
                {
                    Title = "Clătite cu gem",
                    Description = "Amestecă ingredientele, coace clătitele în tigaie și umple-le cu gem.",
                    Ingredients = "200 g făină\n2 ouă\n300 ml lapte\n1 lingură zahăr\ngem după gust",
                    PrepTimeMinutes = 30,
                    Servings = 4,
                    CreatedAt = DateTime.Now.AddDays(-10)
                },
                new Recipe
                {
                    Title = "Ciorbă de legume",
                    Description = "Taie legumele, fierbe-le în apă, acrește cu borș și adaugă leuștean.",
                    Ingredients = "2 morcovi\n1 ceapă\n2 cartofi\n1 ardei\n500 ml borș\nleuștean",
                    PrepTimeMinutes = 60,
                    Servings = 6,
                    CreatedAt = DateTime.Now.AddDays(-7)
                },
                new Recipe
                {
                    Title = "Omletă cu ciuperci",
                    Description = "Călește ciupercile, adaugă ouăle bătute și gătește la foc mic.",
                    Ingredients = "3 ouă\n150 g ciuperci\n1 lingură unt\nsare\npiper",
                    PrepTimeMinutes = 15,
                    Servings = 2,
                    CreatedAt = DateTime.Now.AddDays(-4)
                },
                new Recipe
                {
                    Title = "Paste carbonara",
                    Description = "Fierbe pastele, rumenește baconul și amestecă totul cu ouă și parmezan.",
                    Ingredients = "250 g spaghete\n100 g bacon\n2 ouă\n50 g parmezan\npiper",
                    PrepTimeMinutes = 25,
                    Servings = 2,
                    CreatedAt = DateTime.Now.AddDays(-2)
                },
                new Recipe
                {
                    Title = "Tort de ciocolată",
                    Description = "Coace blatul, prepară crema de ciocolată și asamblează tortul.",
                    Ingredients = "200 g ciocolată\n4 ouă\n150 g zahăr\n100 g făină\n200 ml smântână",
                    PrepTimeMinutes = 90,
                    Servings = 8,
                    CreatedAt = DateTime.Now.AddDays(-1)
                }
            );

            context.SaveChanges();
        }
    }
}
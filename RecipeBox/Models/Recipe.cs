using RecipeBox.Validations;
using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models
{
    public class Recipe
    {
        [Key]
        public int Id { get; set; }

        public string? UserId { get; set; }

        public ApplicationUser? User { get; set; }

        [Required(ErrorMessage = "Titlul este obligatoriu")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrierea este obligatorie")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingredientele sunt obligatorii")]
        public string Ingredients { get; set; } = string.Empty;

        [Required(ErrorMessage = "Timpul de preparare este obligatoriu")]
        [PositiveIntegerValidation(ErrorMessage = "Timpul de preparare trebuie sa fie mai mare decat 0")]
        public int PrepTimeMinutes { get; set; }

        [Required(ErrorMessage = "Numarul de portii este obligatoriu")]
        [PositiveIntegerValidation(ErrorMessage = "Numarul de portii trebuie sa fie mai mare decat 0")]
        public int Servings { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }

        public virtual ICollection<Ingredient> RecipeIngredients { get; set; } = new List<Ingredient>();

        public virtual ICollection<RecipeTag> RecipeTags { get; set; } = new List<RecipeTag>();
    }
}
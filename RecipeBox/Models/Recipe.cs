using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models
{
    public class Recipe
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Titlul este obligatoriu")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrierea este obligatorie")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingredientele sunt obligatorii")]
        public string Ingredients { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Timpul trebuie să fie pozitiv")]
        public int PrepTimeMinutes { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Porțiile trebuie să fie pozitive")]
        public int Servings { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
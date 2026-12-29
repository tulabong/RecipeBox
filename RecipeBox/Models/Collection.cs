using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class Collection
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Numele colecției este obligatoriu!")]
    [StringLength(100, ErrorMessage = "Numele colecției poate avea maximum 100 de caractere.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Descrierea poate avea maximum 500 de caractere.")]
    public string? Description { get; set; }

    public bool IsPublic { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public string UserId { get; set; } = string.Empty;

    public virtual ApplicationUser? User { get; set; }

    public virtual ICollection<CollectionRecipe> CollectionRecipes { get; set; } = new List<CollectionRecipe>();

}
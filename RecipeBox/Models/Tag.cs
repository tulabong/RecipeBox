using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class Tag
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Numele tag-ului este obligatoriu.")]
    [StringLength(50, ErrorMessage = "Numele tag-ului poate avea maximum 50 de caractere.")]
    public string Name { get; set; } = string.Empty;

    public virtual ICollection<RecipeTag> RecipeTags { get; set; } = new List<RecipeTag>();

}
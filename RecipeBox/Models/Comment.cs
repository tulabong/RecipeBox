using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class Comment
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Comentariul nu poate fi gol.")]
    [StringLength(1000, ErrorMessage = "Comentariul poate avea maximum 1000 de caractere.")]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public int RecipeId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public virtual Recipe? Recipe { get; set; }

    public virtual ApplicationUser? User { get; set; }
}
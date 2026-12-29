using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class RecipeVote
{
    public int RecipeId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual Recipe? Recipe { get; set; }

    public virtual ApplicationUser? User { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public enum MealType
{
    [Display(Name = "Mic dejun")]
    MicDejun = 1,

    [Display(Name = "Prânz")]
    Pranz = 2,

    [Display(Name = "Cină")]
    Cina = 3
}

public class MealPlanEntry
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [EnumDataType(typeof(DayOfWeek))]
    public DayOfWeek DayOfWeek { get; set; }

    [EnumDataType(typeof(MealType))]
    public MealType MealType { get; set; }

    public int RecipeId { get; set; }

    public virtual ApplicationUser? User { get; set; }

    public virtual Recipe? Recipe { get; set; }
}
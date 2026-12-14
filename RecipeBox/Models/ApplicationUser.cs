using Microsoft.AspNetCore.Identity;

namespace RecipeBox.Models;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Bio {  get; set; }

    public string? ProfileImageUrl { get; set; }
}


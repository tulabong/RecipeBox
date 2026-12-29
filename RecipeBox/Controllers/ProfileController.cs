using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;

namespace RecipeBox.Controllers;

public class ProfileController : Controller
{

    private readonly ApplicationDbContext _context;

    public ProfileController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return NotFound();

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return NotFound();

        return View(user);
    }
}


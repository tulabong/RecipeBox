using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;
using System.Security.Claims;

namespace RecipeBox.Controllers;

[Authorize]
public class VotesController : Controller
{
    private readonly ApplicationDbContext _context;

    public VotesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int recipeId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var recipeExists = await _context.Recipes.AnyAsync(r => r.Id == recipeId);
        if (!recipeExists)
        {
            return NotFound();
        }

        var vote = await _context.RecipeVotes
            .FirstOrDefaultAsync(v => v.RecipeId == recipeId && v.UserId == userId);

        if (vote == null)
        {
            _context.RecipeVotes.Add(new RecipeVote
            {
                RecipeId = recipeId,
                UserId = userId
            });
        }
        else
        {
            _context.RecipeVotes.Remove(vote);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction("Details", "Recipes", new { id = recipeId });
    }
}
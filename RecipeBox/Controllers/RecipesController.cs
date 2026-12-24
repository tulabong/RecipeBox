
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;
using System.Security.Claims;

namespace RecipeBox.Controllers;

public class RecipesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public RecipesController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    private async Task LoadCategoriesAsync(int? selectedCategoryId = null)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        ViewData["CategoryId"] = new SelectList(categories, "Id", "Name", selectedCategoryId);
    }

    // GET: RECIPES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Recipes.ToListAsync());
    }

    // GET: RECIPES/Details/5
    [HttpGet]
    public async Task<IActionResult> Profile(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return NotFound();

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return NotFound();

        return View(user);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var recipe = await _context.Recipes
            .Include(r => r.Category)
            .Include(r => r.User)
            .Include(r => r.RecipeIngredients)
            .Include(r => r.RecipeTags)
                .ThenInclude(rt => rt.Tag)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
        {
            return NotFound();
        }

        return View(recipe);
    }

    // GET: RECIPES/Create
    [Authorize]
    public async Task<IActionResult> Create()
    {
        var currentUser = await _userManager.GetUserAsync(User);
        ViewBag.CurrentUserName = currentUser != null
            ? $"{currentUser.FirstName} {currentUser.LastName}".Trim()
            : User.Identity?.Name;

        await LoadCategoriesAsync();
        return View();
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Recipe recipe)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        recipe.UserId = userId;
        recipe.CreatedAt = DateTime.UtcNow;

        ModelState.Remove(nameof(Recipe.UserId));
        ModelState.Remove(nameof(Recipe.User));
        ModelState.Remove(nameof(Recipe.Category));
        ModelState.Remove(nameof(Recipe.CreatedAt));

        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == recipe.CategoryId);
        if (!categoryExists)
        {
            ModelState.AddModelError(nameof(Recipe.CategoryId), "Selectează o categorie validă.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(recipe);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = recipe.Id });
        }

        var currentUser = await _userManager.GetUserAsync(User);
        ViewBag.CurrentUserName = currentUser != null
            ? $"{currentUser.FirstName} {currentUser.LastName}".Trim()
            : User.Identity?.Name;

        await LoadCategoriesAsync(recipe.CategoryId);
        return View(recipe);
    }

    // GET: RECIPES/Edit/5
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var recipe = await _context.Recipes.FindAsync(id);
        if (recipe == null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (recipe.UserId != currentUserId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", recipe.CategoryId);
        return View(recipe);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Recipe recipe)
    {
        if (id != recipe.Id)
        {
            return NotFound();
        }

        var existingRecipe = await _context.Recipes
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);

        if (existingRecipe == null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (existingRecipe.UserId != currentUserId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        // Păstrează autorul original și data creării (dacă există)
        recipe.UserId = existingRecipe.UserId;
        recipe.CreatedAt = existingRecipe.CreatedAt;

        ModelState.Remove(nameof(Recipe.UserId));
        ModelState.Remove(nameof(Recipe.User));

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(recipe);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Recipes.Any(e => e.Id == recipe.Id))
                {
                    return NotFound();
                }
                throw;
            }

            return RedirectToAction(nameof(Details), new { id = recipe.Id });
        }

        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", recipe.CategoryId);
        return View(recipe);
    }

    // GET: RECIPES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var recipe = await _context.Recipes
            .FirstOrDefaultAsync(m => m.Id == id);
        if (recipe == null)
        {
            return NotFound();
        }

        return View(recipe);
    }

    // POST: RECIPES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var recipe = await _context.Recipes.FindAsync(id);
        if (recipe != null)
        {
            _context.Recipes.Remove(recipe);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool RecipeExists(int? id)
    {
        return _context.Recipes.Any(e => e.Id == id);
    }
}

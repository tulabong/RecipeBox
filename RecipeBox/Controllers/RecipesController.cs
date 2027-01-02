
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace RecipeBox.Controllers;

public class RecipesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".jpg", ".jpeg", ".png", ".webp" };

    private static readonly HashSet<string> AllowedImageMimeTypes = new(StringComparer.OrdinalIgnoreCase)
        { "image/jpeg", "image/png", "image/webp" };

    private static readonly HashSet<string> AllowedVideoExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".mp4", ".webm", ".mov" };

    private static readonly HashSet<string> AllowedVideoMimeTypes = new(StringComparer.OrdinalIgnoreCase)
        { "video/mp4", "video/webm", "video/quicktime" };

    private const long MaxImageBytes = 10 * 1024 * 1024;   // 10 MB
    private const long MaxVideoBytes = 100 * 1024 * 1024;  // 100 MB

    public RecipesController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment env)
    {
        _context = context;
        _userManager = userManager;
        _env = env;
    }
    private async Task LoadCategoriesAsync(int? selectedCategoryId = null)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        ViewData["CategoryId"] = new SelectList(categories, "Id", "Name", selectedCategoryId);
    }

    private async Task LoadCurrentUserNameAsync()
    {
        var currentUser = await _userManager.GetUserAsync(User);
        ViewBag.CurrentUserName = currentUser != null
            ? $"{currentUser.FirstName} {currentUser.LastName}".Trim()
            : User.Identity?.Name;
    }

    private string GetUploadsRootPath()
    {
        var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        return Path.Combine(webRoot, "uploads");
    }

    private bool ValidateUploadedFile(
        IFormFile? file,
        HashSet<string> allowedExtensions,
        HashSet<string> allowedMimeTypes,
        long maxBytes,
        string modelStateKey,
        string fileLabel)
    {
        if (file == null)
        {
            return true;
        }

        if (file.Length == 0)
        {
            ModelState.AddModelError(modelStateKey, $"Fișierul {fileLabel} este gol.");
            return false;
        }

        if (file.Length > maxBytes)
        {
            var maxMb = maxBytes / (1024 * 1024);
            ModelState.AddModelError(modelStateKey, $"Fișierul {fileLabel} depășește limita de {maxMb} MB.");
            return false;
        }

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrEmpty(extension) ||
            !allowedExtensions.Contains(extension) ||
            !allowedMimeTypes.Contains(file.ContentType))
        {
            var list = string.Join(", ", allowedExtensions);
            ModelState.AddModelError(modelStateKey, $"Tip de fișier invalid pentru {fileLabel}. Permise: {list}.");
            return false;
        }

        return true;
    }

    private async Task<string> SaveFileAsync(IFormFile file, string subFolder)
    {
        var folderPath = Path.Combine(GetUploadsRootPath(), subFolder);
        Directory.CreateDirectory(folderPath);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid()}{extension}";
        var fullPath = Path.Combine(folderPath, fileName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"/uploads/{subFolder}/{fileName}";
    }

    private void DeleteLocalUploadIfExists(string? relativeUrl)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl) ||
            !relativeUrl.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var uploadsRoot = Path.GetFullPath(Path.Combine(webRoot, "uploads")) + Path.DirectorySeparatorChar;
        var relativePath = relativeUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.GetFullPath(Path.Combine(webRoot, relativePath));

        if (fullPath.StartsWith(uploadsRoot, StringComparison.OrdinalIgnoreCase) &&
            System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }

    private static string? TryNormalizeYouTubeEmbedUrl(string? rawUrl)
    {
        if (string.IsNullOrWhiteSpace(rawUrl))
        {
            return null;
        }

        if (!Uri.TryCreate(rawUrl.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return null;
        }

        var host = uri.Host.ToLowerInvariant();
        string? videoId = null;

        if (host == "youtu.be")
        {
            videoId = uri.AbsolutePath.Trim('/');
        }
        else if (host is "youtube.com" or "www.youtube.com" or "m.youtube.com"
                 or "youtube-nocookie.com" or "www.youtube-nocookie.com")
        {
            var path = uri.AbsolutePath;
            if (path.Equals("/watch", StringComparison.OrdinalIgnoreCase))
            {
                var query = QueryHelpers.ParseQuery(uri.Query);
                if (query.TryGetValue("v", out var v))
                {
                    videoId = v.ToString();
                }
            }
            else if (path.StartsWith("/embed/", StringComparison.OrdinalIgnoreCase))
            {
                videoId = path["/embed/".Length..].Trim('/');
            }
            else if (path.StartsWith("/shorts/", StringComparison.OrdinalIgnoreCase))
            {
                videoId = path["/shorts/".Length..].Trim('/');
            }
        }

        if (string.IsNullOrEmpty(videoId) || !Regex.IsMatch(videoId, @"^[a-zA-Z0-9_-]{11}$"))
        {
            return null;
        }

        return $"https://www.youtube.com/embed/{videoId}";
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var recipe = await _context.Recipes
            .Include(r => r.Category)
            .Include(r => r.User)
            .Include(r => r.RecipeTags)
                .ThenInclude(rt => rt.Tag)
                            .Include(r => r.RecipeVotes)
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
        await LoadCurrentUserNameAsync();
        await LoadCategoriesAsync();
        return View();
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(100 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 100 * 1024 * 1024)]
    public async Task<IActionResult> Create(Recipe recipe, IFormFile? imageFile, IFormFile? videoFile)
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

        string? normalizedEmbedUrl = null;
        if (!string.IsNullOrWhiteSpace(recipe.VideoEmbedUrl))
        {
            normalizedEmbedUrl = TryNormalizeYouTubeEmbedUrl(recipe.VideoEmbedUrl);
            if (normalizedEmbedUrl == null)
            {
                ModelState.AddModelError(nameof(Recipe.VideoEmbedUrl),
                    "Introdu un link YouTube valid (watch, youtu.be, shorts sau embed).");
            }
        }

        ValidateUploadedFile(imageFile, AllowedImageExtensions, AllowedImageMimeTypes,
            MaxImageBytes, nameof(imageFile), "imagine");
        ValidateUploadedFile(videoFile, AllowedVideoExtensions, AllowedVideoMimeTypes,
            MaxVideoBytes, nameof(videoFile), "video");

        if (ModelState.IsValid)
        {
            recipe.VideoEmbedUrl = normalizedEmbedUrl;

            string? savedImageUrl = null;
            string? savedVideoUrl = null;

            try
            {
                if (imageFile != null)
                {
                    savedImageUrl = await SaveFileAsync(imageFile, "images");
                    recipe.ImageUrl = savedImageUrl;
                }

                if (videoFile != null)
                {
                    savedVideoUrl = await SaveFileAsync(videoFile, "videos");
                    recipe.VideoUrl = savedVideoUrl;
                }

                _context.Add(recipe);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new { id = recipe.Id });
            }
            catch
            {
                DeleteLocalUploadIfExists(savedImageUrl);
                DeleteLocalUploadIfExists(savedVideoUrl);
                throw;
            }
        }

        await LoadCurrentUserNameAsync();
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
    [RequestSizeLimit(60 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 60 * 1024 * 1024)]
    public async Task<IActionResult> Edit(int id, Recipe recipe, IFormFile? imageFile, IFormFile? videoFile)
    {
        if (id != recipe.Id)
        {
            return NotFound();
        }

        var existingRecipe = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == id);
        if (existingRecipe == null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (existingRecipe.UserId != currentUserId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        ModelState.Remove(nameof(Recipe.UserId));
        ModelState.Remove(nameof(Recipe.User));
        ModelState.Remove(nameof(Recipe.Category));
        ModelState.Remove(nameof(Recipe.CreatedAt));

        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == recipe.CategoryId);
        if (!categoryExists)
        {
            ModelState.AddModelError(nameof(Recipe.CategoryId), "Selectează o categorie validă.");
        }

        string? normalizedEmbedUrl = null;
        if (!string.IsNullOrWhiteSpace(recipe.VideoEmbedUrl))
        {
            normalizedEmbedUrl = TryNormalizeYouTubeEmbedUrl(recipe.VideoEmbedUrl);
            if (normalizedEmbedUrl == null)
            {
                ModelState.AddModelError(nameof(Recipe.VideoEmbedUrl),
                    "Introdu un link YouTube valid (watch, youtu.be, shorts sau embed).");
            }
        }

        ValidateUploadedFile(imageFile, AllowedImageExtensions, AllowedImageMimeTypes,
            MaxImageBytes, nameof(imageFile), "imagine");
        ValidateUploadedFile(videoFile, AllowedVideoExtensions, AllowedVideoMimeTypes,
            MaxVideoBytes, nameof(videoFile), "video");

        if (ModelState.IsValid)
        {
            existingRecipe.Title = recipe.Title;
            existingRecipe.Description = recipe.Description;
            existingRecipe.Ingredients = recipe.Ingredients;
            existingRecipe.PrepTimeMinutes = recipe.PrepTimeMinutes;
            existingRecipe.Servings = recipe.Servings;
            existingRecipe.CategoryId = recipe.CategoryId;
            existingRecipe.VideoEmbedUrl = normalizedEmbedUrl;

            var oldImageUrl = existingRecipe.ImageUrl;
            var oldVideoUrl = existingRecipe.VideoUrl;
            string? savedImageUrl = null;
            string? savedVideoUrl = null;

            try
            {
                if (imageFile != null)
                {
                    savedImageUrl = await SaveFileAsync(imageFile, "images");
                    existingRecipe.ImageUrl = savedImageUrl;
                }

                if (videoFile != null)
                {
                    savedVideoUrl = await SaveFileAsync(videoFile, "videos");
                    existingRecipe.VideoUrl = savedVideoUrl;
                }

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                DeleteLocalUploadIfExists(savedImageUrl);
                DeleteLocalUploadIfExists(savedVideoUrl);

                if (!RecipeExists(id))
                {
                    return NotFound();
                }
                throw;
            }
            catch
            {
                DeleteLocalUploadIfExists(savedImageUrl);
                DeleteLocalUploadIfExists(savedVideoUrl);
                throw;
            }

            if (savedImageUrl != null)
            {
                DeleteLocalUploadIfExists(oldImageUrl);
            }

            if (savedVideoUrl != null)
            {
                DeleteLocalUploadIfExists(oldVideoUrl);
            }

            return RedirectToAction(nameof(Details), new { id = existingRecipe.Id });
        }

        recipe.UserId = existingRecipe.UserId;
        recipe.CreatedAt = existingRecipe.CreatedAt;
        recipe.ImageUrl = existingRecipe.ImageUrl;
        recipe.VideoUrl = existingRecipe.VideoUrl;

        await LoadCategoriesAsync(recipe.CategoryId);
        return View(recipe);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var recipe = await _context.Recipes
            .Include(r => r.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (recipe == null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (recipe.UserId != currentUserId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        return View(recipe);
    }

    // POST: Recipes/Delete/5
    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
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

        var imageUrl = recipe.ImageUrl;
        var videoUrl = recipe.VideoUrl;

        _context.Recipes.Remove(recipe);
        await _context.SaveChangesAsync();

        DeleteLocalUploadIfExists(imageUrl);
        DeleteLocalUploadIfExists(videoUrl);

        return RedirectToAction("Index", "Home");
    }

    private bool RecipeExists(int id)
    {
        return _context.Recipes.Any(e => e.Id == id);
    }
}
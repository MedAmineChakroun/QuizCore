using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizCore.Data;
using QuizCore.Models;
using System.Security.Claims;

namespace QuizCore.Controllers;

[Authorize] // you must be logged in to see anything here
public class QuizzesController : Controller
{
    private readonly ApplicationDbContext _context;

    public QuizzesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // READ: list all quizzes (LINQ: Include + OrderBy)
    // READ: list all quizzes, with the current user's best attempt for each
    public async Task<IActionResult> Index()
    {
        var quizzes = await _context.Quizzes
            .Include(q => q.Questions)
            .OrderBy(q => q.Title)
            .ToListAsync();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var myAttempts = await _context.Attempts
            .Where(a => a.UserId == userId)
            .ToListAsync();

        // Best = highest percentage, since a quiz's question count can change
        ViewData["BestAttempts"] = myAttempts
            .GroupBy(a => a.QuizId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderByDescending(a => (double)a.Score / a.Total)
                      .ThenByDescending(a => a.DateTaken)
                      .First());

        return View(quizzes);
    }

    // READ: one quiz with its questions (LINQ: FirstOrDefault)
    public async Task<IActionResult> Details(int id)
    {
        var quiz = await _context.Quizzes
            .Include(q => q.Questions)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (quiz == null) return NotFound();

        return View(quiz);
    }

    // CREATE: show the empty form
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // CREATE: save the new quiz
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Title,Description")] Quiz quiz)
    {
        if (!ModelState.IsValid) return View(quiz);

        _context.Quizzes.Add(quiz);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // UPDATE: show the form filled with the current values
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var quiz = await _context.Quizzes.FindAsync(id);
        if (quiz == null) return NotFound();

        return View(quiz);
    }

    // UPDATE: save the changes
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("Title,Description")] Quiz model)
    {
        var quiz = await _context.Quizzes.FindAsync(id);
        if (quiz == null) return NotFound();

        if (!ModelState.IsValid) return View(quiz);

        quiz.Title = model.Title;
        quiz.Description = model.Description;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // DELETE: ask for confirmation
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var quiz = await _context.Quizzes.FirstOrDefaultAsync(q => q.Id == id);
        if (quiz == null) return NotFound();

        return View(quiz);
    }

    // DELETE: really delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var quiz = await _context.Quizzes.FindAsync(id);
        if (quiz != null)
        {
            _context.Quizzes.Remove(quiz);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
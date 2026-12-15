using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizCore.Data;
using QuizCore.Models;

namespace QuizCore.Controllers;

[Authorize(Roles = "Admin")] // the whole controller is Admin only
public class QuestionsController : Controller
{
    private readonly ApplicationDbContext _context;

    public QuestionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // CREATE: empty form, we receive the quiz id from the link
    public async Task<IActionResult> Create(int quizId)
    {
        var quizExists = await _context.Quizzes.AnyAsync(q => q.Id == quizId); // LINQ: Any
        if (!quizExists) return NotFound();

        return View(new Question { QuizId = quizId });
    }

    // CREATE: save
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("QuizId,Text,OptionA,OptionB,OptionC,OptionD,CorrectOption")] Question question)
    {
        if (!ModelState.IsValid) return View(question);

        _context.Questions.Add(question);
        await _context.SaveChangesAsync();
        return RedirectToAction("Details", "Quizzes", new { id = question.QuizId });
    }

    // UPDATE: form with current values
    public async Task<IActionResult> Edit(int id)
    {
        var question = await _context.Questions.FindAsync(id);
        if (question == null) return NotFound();

        return View(question);
    }

    // UPDATE: save
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("Text,OptionA,OptionB,OptionC,OptionD,CorrectOption")] Question model)
    {
        var question = await _context.Questions.FindAsync(id);
        if (question == null) return NotFound();

        if (!ModelState.IsValid) return View(question);

        question.Text = model.Text;
        question.OptionA = model.OptionA;
        question.OptionB = model.OptionB;
        question.OptionC = model.OptionC;
        question.OptionD = model.OptionD;
        question.CorrectOption = model.CorrectOption;
        await _context.SaveChangesAsync();

        return RedirectToAction("Details", "Quizzes", new { id = question.QuizId });
    }

    // DELETE: confirmation page
    public async Task<IActionResult> Delete(int id)
    {
        var question = await _context.Questions.FirstOrDefaultAsync(q => q.Id == id);
        if (question == null) return NotFound();

        return View(question);
    }

    // DELETE: really delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var question = await _context.Questions.FindAsync(id);
        if (question == null) return NotFound();

        var quizId = question.QuizId;
        _context.Questions.Remove(question);
        await _context.SaveChangesAsync();

        return RedirectToAction("Details", "Quizzes", new { id = quizId });
    }
}
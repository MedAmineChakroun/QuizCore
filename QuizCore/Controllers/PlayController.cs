using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizCore.Data;
using QuizCore.Models;
using QuizCore.Models.ViewModels;

namespace QuizCore.Controllers
{
    [Authorize] 
    public class PlayController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PlayController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Shows all questions of a quiz with radio buttons
        public async Task<IActionResult> Start(int id)
        {
            var quiz = await _context.Quizzes.FirstOrDefaultAsync(q => q.Id == id);
            if (quiz == null) return NotFound();

            // LINQ Any: a quiz without questions cannot be played
            bool hasQuestions = await _context.Questions.AnyAsync(q => q.QuizId == id);
            if (!hasQuestions)
            {
                TempData["Error"] = "This quiz has no questions yet.";
                return RedirectToAction("Index", "Quizzes");
            }

            // LINQ Where: questions of this quiz only
            var model = new PlayViewModel
            {
                QuizId = quiz.Id,
                QuizTitle = quiz.Title,
                Questions = await _context.Questions
                    .Where(q => q.QuizId == id)
                    .ToListAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(int quizId,
    Dictionary<int, string>? answers, Dictionary<int, string>? secondsLeft)
        {
            answers ??= new();
            secondsLeft ??= new();

            var questions = await _context.Questions
                .Where(q => q.QuizId == quizId)
                .ToListAsync();
            if (!questions.Any()) return NotFound();
            int score = 0;
            int finalScore = 0;
            var attemptAnswers = new List<AttemptAnswer>();

            foreach (var q in questions)
            {
                answers.TryGetValue(q.Id, out var selected);
                secondsLeft.TryGetValue(q.Id, out var seconds);

                if (selected == q.CorrectOption)
                {
                    score++;
                    finalScore += int.TryParse(seconds, out var s) ? s : 0;   // wrong = 0
                }

                attemptAnswers.Add(new AttemptAnswer
                {
                    QuestionId = q.Id,
                    SelectedOption = selected,
                    SecondsLeft = seconds
                });
            }

            var attempt = new Attempt
            {
                QuizId = quizId,
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                Score = score,
                Total = questions.Count,
                FinalScore = finalScore,
                DateTaken = DateTime.Now,
                Answers = attemptAnswers
            };
            _context.Attempts.Add(attempt);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Result), new { id = attempt.Id });
        }
        // Shows the score and the right / wrong answers (only for the owner of the attempt)
        public async Task<IActionResult> Result(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var attempt = await _context.Attempts
                .Include(a => a.Quiz)
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
            if (attempt == null) return NotFound();

            // the answers come with the attempt, the questions are loaded here
            var ids = attempt.Answers.Select(a => a.QuestionId).ToList();
            ViewBag.Questions = await _context.Questions
                .Where(q => ids.Contains(q.Id))
                .ToDictionaryAsync(q => q.Id);

            return View(attempt);
        }

        // Lists the logged-in user's past attempts, newest first
        public async Task<IActionResult> MyAttempts()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // LINQ Where + OrderByDescending: only my attempts, sorted by date
            var attempts = await _context.Attempts
                .Include(a => a.Quiz)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.DateTaken)
                .ToListAsync();

            return View(attempts);
        }
    }
}
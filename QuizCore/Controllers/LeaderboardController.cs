using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizCore.Data;
using QuizCore.Models.ViewModels;

namespace QuizCore.Controllers
{
    public class LeaderboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LeaderboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Top 10 players of one quiz (best final score per user)
        public async Task<IActionResult> Index(int? id)
        {
            var model = new LeaderboardViewModel();
            model.Quizzes = await _context.Quizzes.OrderBy(q => q.Title).ToListAsync();

            if (!model.Quizzes.Any()) return View(model);

            // no quiz chosen yet -> take the first one
            model.QuizId = id ?? model.Quizzes.First().Id;

            // LINQ GroupBy: one row per user with their best scores
            var best = await _context.Attempts
                .Where(a => a.QuizId == model.QuizId)
                .GroupBy(a => a.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    BestScore = g.Max(a => a.Score),
                    FinalScore = g.Max(a => a.FinalScore),
                    Total = g.Max(a => a.Total),
                    Attempts = g.Count()
                })
                .OrderByDescending(x => x.FinalScore)
                .ThenByDescending(x => x.BestScore)
                .Take(10)
                .ToListAsync();

            // get the user names for those ids
            var userIds = best.Select(x => x.UserId).ToList();
            var names = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.UserName);

            // LINQ Select: build the rows for the view
            model.Rows = best.Select(x => new LeaderboardRow
            {
                UserName = names.GetValueOrDefault(x.UserId) ?? "Unknown",
                BestScore = x.BestScore,
                FinalScore = x.FinalScore,
                Total = x.Total,
                Attempts = x.Attempts
            }).ToList();

            return View(model);
        }
    }
}
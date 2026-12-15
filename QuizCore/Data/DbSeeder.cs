using Microsoft.AspNetCore.Identity;
using QuizCore.Data;
using QuizCore.Models;

namespace QuizGame.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var context = services.GetRequiredService<ApplicationDbContext>();

        // 1. Create the Admin role if it doesn't exist
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        // 2. Create the admin user if it doesn't exist
        var adminEmail = "admin@quiz.com";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "Admin123!");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // 3. Add a sample quiz if the table is empty
        if (!context.Quizzes.Any())
        {
            var quiz = new Quiz
            {
                Title = "General Knowledge",
                Description = "A quick quiz to test the app.",
                Questions = new List<Question>
                {
                    new Question
                    {
                        Text = "What is the capital of France?",
                        OptionA = "Berlin", OptionB = "Paris",
                        OptionC = "Madrid", OptionD = "Rome",
                        CorrectOption = "B"
                    },
                    new Question
                    {
                        Text = "How many days are in a week?",
                        OptionA = "5", OptionB = "6",
                        OptionC = "7", OptionD = "8",
                        CorrectOption = "C"
                    },
                    new Question
                    {
                        Text = "Which language is used with ASP.NET Core MVC?",
                        OptionA = "C#", OptionB = "Python",
                        OptionC = "Ruby", OptionD = "PHP",
                        CorrectOption = "A"
                    }
                }
            };

            context.Quizzes.Add(quiz);
            await context.SaveChangesAsync();
        }
    }
}
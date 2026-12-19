using Microsoft.AspNetCore.Identity;

namespace QuizCore.Models;


public class Attempt
{
    public int Id { get; set; }

    public int QuizId { get; set; }
    public Quiz? Quiz { get; set; }

    public string UserId { get; set; } = "";
    public IdentityUser? User { get; set; }

    public int Score { get; set; }
    public int Total { get; set; }
    public int FinalScore { get; set; }
    public DateTime DateTaken { get; set; }


    // Array of { QuestionId, SelectedOption }, saved as JSON in the Attempts row
    public List<AttemptAnswer> Answers { get; set; } = new();
}

public class AttemptAnswer
{
    public int QuestionId { get; set; }
    public string? SelectedOption { get; set; }   

    public string? SecondsLeft { get; set; }
}
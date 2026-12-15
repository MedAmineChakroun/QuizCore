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
    public DateTime DateTaken { get; set; }
}
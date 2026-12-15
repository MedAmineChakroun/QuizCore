using System.ComponentModel.DataAnnotations;

namespace QuizCore.Models;

public class Question
{
    public int Id { get; set; }


    public int QuizId { get; set; }
    public Quiz? Quiz { get; set; }

    [Required]
    public string Text { get; set; } = "";

    [Required]
    public string OptionA { get; set; } = "";
    [Required]
    public string OptionB { get; set; } = "";
    [Required]
    public string OptionC { get; set; } = "";
    [Required]
    public string OptionD { get; set; } = "";

    // "A", "B", "C" or "D"
    [Required]
    public string CorrectOption { get; set; } = "A";
}
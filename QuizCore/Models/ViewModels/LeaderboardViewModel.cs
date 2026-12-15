namespace QuizCore.Models.ViewModels
{
    public class LeaderboardViewModel
    {
        public int QuizId { get; set; }
        public List<Quiz> Quizzes { get; set; } = new();   // for the dropdown
        public List<LeaderboardRow> Rows { get; set; } = new();
    }
}
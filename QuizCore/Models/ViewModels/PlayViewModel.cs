namespace QuizCore.Models.ViewModels
{
    public class PlayViewModel
    {
        public int QuizId { get; set; }
        public string QuizTitle { get; set; } = "";
        public List<Question> Questions { get; set; } = new();
    }
}
namespace QuizCore.Models.ViewModels
{
    public class LeaderboardRow
    {
        public string UserName { get; set; } = "";
        public int BestScore { get; set; }
        public int Total { get; set; }
        public int Attempts { get; set; }


        public int FinalScore { get; set; }
    }
}
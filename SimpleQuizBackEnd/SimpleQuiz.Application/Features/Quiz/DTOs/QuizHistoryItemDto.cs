namespace SimpleQuiz.Application.Features.Quiz.DTOs {
    // One item in the History list
    public class QuizHistoryItemDto {
        public Guid SessionId { get; set; }
        public DateTime StartTime { get; set; }
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public double Percentage { get; set; }
        public string Grade { get; set; } = string.Empty;
        public int TimeTakenSeconds { get; set; }
    }
}
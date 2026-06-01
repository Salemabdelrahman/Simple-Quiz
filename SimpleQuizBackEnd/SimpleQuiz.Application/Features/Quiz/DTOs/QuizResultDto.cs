namespace SimpleQuiz.Application.Features.Quiz.DTOs {
    public class QuizResultDto {
        public Guid SessionId { get; set; }
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public double Percentage { get; set; }
        public string Grade { get; set; } = string.Empty;
        public int TimeTakenSeconds { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public List<QuizResultQuestionDto> Questions { get; set; } = new();
    }
}
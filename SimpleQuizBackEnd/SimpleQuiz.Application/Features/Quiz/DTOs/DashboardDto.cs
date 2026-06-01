namespace SimpleQuiz.Application.Features.Quiz.DTOs {
    public class DashboardDto {
        public string FirstName { get; set; } = string.Empty;
        public int TotalQuizzes { get; set; }
        public double AverageScore { get; set; }
        public int BestScore { get; set; }
        public DateTime? LastQuizDate { get; set; }
        public string? LastQuizGrade { get; set; }
    }
}
namespace SimpleQuiz.Application.Features.Quiz.DTOs {
    public class StartQuizResponseDto {
        public Guid SessionId { get; set; }
        public DateTime StartTime { get; set; }
        public int TimeLimitSeconds { get; set; }
        public List<QuizQuestionDto> Questions { get; set; } = new();
    }
}
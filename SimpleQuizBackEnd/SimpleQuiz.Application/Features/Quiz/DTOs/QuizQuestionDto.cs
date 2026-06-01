namespace SimpleQuiz.Application.Features.Quiz.DTOs {
    public class QuizQuestionDto {
        public Guid Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public List<QuizOptionDto> Options { get; set; } = new();
    }
}
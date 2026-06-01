namespace SimpleQuiz.Application.Features.Quiz.DTOs {
    // Each question is represented on the results screen — the correct answer and the option chosen by the user are displayed.
    public class QuizResultQuestionDto {
        public Guid QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string? SelectedOptionText { get; set; }
        public string CorrectOptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}
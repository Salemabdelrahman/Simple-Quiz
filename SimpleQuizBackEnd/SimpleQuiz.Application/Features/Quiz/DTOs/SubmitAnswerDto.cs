namespace SimpleQuiz.Application.Features.Quiz.DTOs {
    public class SubmitAnswerDto {
        public Guid QuestionId { get; set; }
        public Guid? SelectedOptionId { get; set; } // null If he doesn't answer
    }
}
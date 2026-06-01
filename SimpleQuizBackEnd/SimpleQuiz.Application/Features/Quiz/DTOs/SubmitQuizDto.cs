using System.ComponentModel.DataAnnotations;

namespace SimpleQuiz.Application.Features.Quiz.DTOs {
    public class SubmitQuizDto {
        [Required]
        public Guid QuizSessionId { get; set; }

        [Required]
        public List<SubmitAnswerDto> Answers { get; set; } = new();
    }
}
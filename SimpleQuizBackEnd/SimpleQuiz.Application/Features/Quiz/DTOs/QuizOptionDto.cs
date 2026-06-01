namespace SimpleQuiz.Application.Features.Quiz.DTOs {
    public class QuizOptionDto {
        public Guid Id { get; set; }
        public string Text { get; set; } = string.Empty;
        // IsCorrect is intentionally not here — we don't send it to the client
        
    }
    
}
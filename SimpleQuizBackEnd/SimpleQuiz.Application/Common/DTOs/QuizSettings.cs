namespace SimpleQuiz.Application.Common.DTOs {
    public class QuizSettings {
        public int NumberOfQuestions { get; set; } = 10;
        public int TimeLimitMinutes { get; set; } = 15;
        public int GraceSeconds { get; set; } = 30;
    }
}
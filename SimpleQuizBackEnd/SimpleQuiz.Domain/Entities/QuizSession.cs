using SimpleQuiz.Domain.Common;
using SimpleQuiz.Domain.Enums;

namespace SimpleQuiz.Domain.Entities
{
    public class QuizSession : BaseEntity
    {
       public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!; // ApplicationUser Table
        public DateTime StartTime { get; set; } = DateTime.UtcNow;
        public DateTime? EndTime { get; set; }
        public int TimeLimitSeconds { get; set; }
        public QuizStatus Status { get; set; } = QuizStatus.InProgress;
        public int? Score { get; set; }

        // Navigation Property QuizSession One → Many QuizSessionQuestions
        public ICollection<QuizSessionQuestion> QuizSessionQuestions { get; set; } = new List<QuizSessionQuestion>();
    }
}

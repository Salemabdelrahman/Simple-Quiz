

using SimpleQuiz.Domain.Common;

namespace SimpleQuiz.Domain.Entities
{
    public class QuestionOption : BaseEntity
    {

        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public Guid QuestionId { get; set; } // Each Option needs to know which question it belongs to (Foreign Key)

        // Navigation Property 
        public Question Question { get; set; } = null!;

    }
}

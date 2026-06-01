using SimpleQuiz.Domain.Common;
using SimpleQuiz.Domain.Enums;

namespace SimpleQuiz.Domain.Entities
{
    public class Question : BaseAuditableEntity
    {
        public string Text { get; set; } = string.Empty;
        public QuestionType Type { get; set; } = QuestionType.MultipleChoice;
        public bool IsActive { get; set; } = true;
        public Difficulty Difficulty { get; set; } = Difficulty.Medium; // Difficulty level — available for expansion
        
        // Navigation Property
        public ICollection<QuestionOption> Options { get; set; } = new List<QuestionOption>(); // One-to-Many, ICollection Not IEnumerable => Add/Delete 



    }
}

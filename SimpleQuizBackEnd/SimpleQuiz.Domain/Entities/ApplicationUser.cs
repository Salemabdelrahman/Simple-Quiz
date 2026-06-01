using Microsoft.AspNetCore.Identity;


namespace SimpleQuiz.Domain.Entities
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public ICollection<QuizSession> QuizSessions { get; set; } = new List<QuizSession>(); // One to Many 
    }
}

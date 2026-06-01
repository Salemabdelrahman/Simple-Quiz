

using SimpleQuiz.Domain.Entities;

namespace SimpleQuiz.Application.Interfaces {
    public interface IQuizSessionRepository
    {
        Task<QuizSession?> GetActiveSessionByUserIdAsync(Guid userId); // For checking if there's an active session for a user
        Task<QuizSession?> GetByIdWithQuestionsAsync(Guid sessionId); // For retrieving session details along with questions
        Task<(List<QuizSession> Sessions, int TotalCount)> GetUserHistoryAsync(string userId, int pageNumber, int pageSize); // For pagination
        Task AddAsync(QuizSession session); // For creating a new quiz session
        void Update(QuizSession session); // For updating session details (like score, end time, etc.)
    }
}

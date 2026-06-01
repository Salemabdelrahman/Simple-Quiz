
using Microsoft.EntityFrameworkCore;
using SimpleQuiz.Application.Interfaces;
using SimpleQuiz.Domain.Entities;
using SimpleQuiz.Domain.Enums;
using SimpleQuiz.Infrastructure.Persistence;

namespace SimpleQuiz.Infrastructure.Repositories {
    public class QuizSessionRepository : IQuizSessionRepository {

        // Database context
        private readonly AppDbContext _appDbContext;
        public QuizSessionRepository(AppDbContext appDbContext) {
            _appDbContext = appDbContext;
        }

        // ------------------------------ Methods ------------------------------
        // Get active session for a user (if any)
        public async Task<QuizSession?> GetActiveSessionByUserIdAsync(Guid userId) {
            return await _appDbContext.QuizSessions
                .Include(s => s.QuizSessionQuestions) // Include the related QuizSessionQuestions
                .ThenInclude(q => q.Question) // Include the related Question for each QuizSessionQuestion
                    .ThenInclude(q => q.Options) // Include the related QuestionOptions for each Question
            .FirstOrDefaultAsync(s =>
                s.UserId == userId &&
                s.Status == QuizStatus.InProgress); // Only consider sessions that are currently in progress
        }
        // Get session by ID, including related questions and options
        public async Task<QuizSession?> GetByIdWithQuestionsAsync(Guid sessionId) 
        {
            return await _appDbContext.QuizSessions
         .Include(s => s.QuizSessionQuestions)
             .ThenInclude(q => q.Question)
                 .ThenInclude(q => q.Options)
         .Include(s => s.QuizSessionQuestions)
             .ThenInclude(q => q.SelectedOption)
         .FirstOrDefaultAsync(s => s.Id == sessionId);
        }

        // Get User's quiz history with pagination
        public async Task<(List<QuizSession> Sessions, int TotalCount)> GetUserHistoryAsync(string userId, int pageNumber, int pageSize) {
            var userGuid = Guid.Parse(userId);
            var query = _appDbContext.QuizSessions
                .Where(s => s.UserId == userGuid && s.Status == QuizStatus.Completed)
                .OrderByDescending(s => s.StartTime); // Order by most recent sessions first

            var totalCount = await query.CountAsync(); // Get total count for pagination

            var sessions = await query
                .Skip((pageNumber - 1) * pageSize) // Skip previous pages
                .Take(pageSize) // Take the current page
                .AsNoTracking() // No tracking for read-only queries
                .ToListAsync();

            return (sessions, totalCount);
        }

        // Add a new quiz session to the database
        public async Task AddAsync(QuizSession session) {
            await _appDbContext.QuizSessions.AddAsync(session);
        }

        // Update an existing quiz session in the database
        public void Update(QuizSession session) {
            _appDbContext.QuizSessions.Update(session);
        }
    }
}

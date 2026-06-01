
using Microsoft.EntityFrameworkCore;
using SimpleQuiz.Application.Interfaces;
using SimpleQuiz.Domain.Entities;
using SimpleQuiz.Infrastructure.Persistence;

namespace SimpleQuiz.Infrastructure.Repositories {
    public class QuestionRepository : IQuestionRepository {

        // Database context
        private readonly AppDbContext _appDbContext;
        public QuestionRepository(AppDbContext appDbContext) {
            _appDbContext = appDbContext;
        }

        // ------------------------------ Methods ------------------------------
        // Get random active questions
        public async Task<List<Question>> GetRandomActiveQuestionsAsync(int count) {
            return await _appDbContext.Questions
                .Where(q => q.IsActive) // Only active questions
                .Include(q => q.Options) // Include Options for each question
                .OrderBy(q => Guid.NewGuid()) // Randomize order
                .Take(count)
                .ToListAsync();
        }

        // Get question by ID with options
        public async Task<Question?> GetByIdWithOptionsAsync(Guid id) {
            return await _appDbContext.Questions
                .Include(q => q.Options) // Include Options for the question
                .AsNoTracking() // No tracking for read-only operation
                .FirstOrDefaultAsync(q => q.Id == id); // Find question by ID
        }
        public async Task<int> GetActiveQuestionsCountAsync() {
            return await _appDbContext.Questions
                 .CountAsync(q => q.IsActive); // Only count active questions

        }


    }
}

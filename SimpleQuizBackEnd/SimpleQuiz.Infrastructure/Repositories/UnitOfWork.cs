
using SimpleQuiz.Application.Interfaces;
using SimpleQuiz.Infrastructure.Persistence;

namespace SimpleQuiz.Infrastructure.Repositories {
    public class UnitOfWork : IUnitOfWork {

        // Database context
        private readonly AppDbContext _appDbContext;
        // Repositories - initialized lazily to avoid unnecessary instantiation
        private IQuestionRepository? _questions;
        private IQuizSessionRepository? _quizSessions;
        public UnitOfWork(AppDbContext appDbContext) {
            _appDbContext = appDbContext;
        }

        // ------------------------------ Methods ------------------------------

        public IQuestionRepository QuestionRepository => _questions ??= new QuestionRepository(_appDbContext);

        public IQuizSessionRepository QuizSessionRepository => _quizSessions ??= new QuizSessionRepository(_appDbContext);

        // Save all changes to the database in a single transaction
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) {
            return await _appDbContext.SaveChangesAsync(cancellationToken);
        }
    }
}

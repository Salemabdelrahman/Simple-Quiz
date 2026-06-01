
namespace SimpleQuiz.Application.Interfaces {

    // multiple processes are either performed together or fail together.
    public interface IUnitOfWork {
        IQuestionRepository QuestionRepository { get; }
        IQuizSessionRepository QuizSessionRepository { get; }

        // SaveChanges — Writes all changes to the database in a single transaction
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}

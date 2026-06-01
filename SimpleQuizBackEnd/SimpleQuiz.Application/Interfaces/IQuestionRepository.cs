

using SimpleQuiz.Domain.Entities;

namespace SimpleQuiz.Application.Interfaces {
    public interface IQuestionRepository 
    {
        Task<List<Question>> GetRandomActiveQuestionsAsync(int count); // Method to fetch random active questions
        Task<Question?> GetByIdWithOptionsAsync(Guid id); // Method to fetch a question by ID along with its options
        Task<int> GetActiveQuestionsCountAsync(); // Are there enough active questions to start a quiz? ( 10 Questions )
    }
}

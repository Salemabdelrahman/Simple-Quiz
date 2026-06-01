using SimpleQuiz.Application.Features.Quiz.DTOs;

namespace SimpleQuiz.Application.Features.Quiz.Interfaces {
    public interface IQuizService {
        Task<DashboardDto> GetDashboardAsync(string userId);

        Task<StartQuizResponseDto> StartQuizAsync(string userId);
        Task<QuizResultDto> SubmitQuizAsync(string userId, SubmitQuizDto dto);
        Task<QuizResultDto> GetResultAsync(string userId, Guid sessionId);
        Task<PaginatedHistoryDto> GetHistoryAsync(string userId, int page, int pageSize);
    }
}
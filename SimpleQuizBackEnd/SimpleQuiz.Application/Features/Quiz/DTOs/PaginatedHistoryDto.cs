namespace SimpleQuiz.Application.Features.Quiz.DTOs {
    public class PaginatedHistoryDto {
        public List<QuizHistoryItemDto> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
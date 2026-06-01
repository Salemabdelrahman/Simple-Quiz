using Microsoft.Extensions.Options;
using SimpleQuiz.Application.Common.DTOs;
using SimpleQuiz.Application.Features.Quiz.DTOs;
using SimpleQuiz.Application.Features.Quiz.Interfaces;
using SimpleQuiz.Application.Interfaces;
using SimpleQuiz.Domain.DomainException;
using SimpleQuiz.Domain.Entities;
using SimpleQuiz.Domain.Enums;

namespace SimpleQuiz.Infrastructure.Services {
    public class QuizService : IQuizService {
        private readonly IUnitOfWork _unitOfWork;
        private readonly QuizSettings _quizSettings;

        public QuizService(
            IUnitOfWork unitOfWork,
            IOptions<QuizSettings> quizSettings) {
            _unitOfWork = unitOfWork;
            _quizSettings = quizSettings.Value;
        }

        public async Task<DashboardDto> GetDashboardAsync(string userId) {
            var userGuid = Guid.Parse(userId);

            var (sessions, totalCount) =
                await _unitOfWork.QuizSessionRepository
                    .GetUserHistoryAsync(
                        userId,
                        1,
                        int.MaxValue);

            var bestScore = sessions.Any()
                ? sessions.Max(s => s.Score ?? 0)
                : 0;

            var averageScore = sessions.Any()
                ? Math.Round(
                    sessions.Average(s => s.Score ?? 0),
                    1)
                : 0;

            var lastSession = sessions.FirstOrDefault();

            return new DashboardDto
            {
                FirstName = string.Empty,
                TotalQuizzes = totalCount,
                AverageScore = averageScore,
                BestScore = bestScore,
                LastQuizDate = lastSession?.StartTime,
                LastQuizGrade = lastSession != null
                    ? CalculateGrade(
                        lastSession.Score ?? 0,
                        _quizSettings.NumberOfQuestions)
                    : null
            };
        }

        public async Task<StartQuizResponseDto> StartQuizAsync(string userId) {
            var userGuid = Guid.Parse(userId);

            // Check if user already has an active quiz session
            var activeSession =
                await _unitOfWork.QuizSessionRepository
                    .GetActiveSessionByUserIdAsync(userGuid);

            if (activeSession != null) {
                var now = DateTime.UtcNow;

                var elapsedSeconds =
                    (now - activeSession.StartTime).TotalSeconds;

                var allowedSeconds =
                    activeSession.TimeLimitSeconds +
                    _quizSettings.GraceSeconds;

                // Session expired automatically
                if (elapsedSeconds > allowedSeconds) {
                    activeSession.Status = QuizStatus.Expired;
                    activeSession.EndTime = now;

                    _unitOfWork.QuizSessionRepository.Update(activeSession);

                    await _unitOfWork.SaveChangesAsync();
                }
                else {
                    // Instead of throwing an error, return the existing active session so the user can resume
                    var random = new Random();  // <-- تعريف random هنا
                    var existingQuestionDtos = activeSession.QuizSessionQuestions
                        .Select(sq => sq.Question)
                        .Select(q => new QuizQuestionDto
                        {
                            Id = q.Id,
                            Text = q.Text,
                            Options = q.Options
                                .OrderBy(_ => random.Next())  // استخدام random
                                .Select(o => new QuizOptionDto
                                {
                                    Id = o.Id,
                                    Text = o.Text
                                })
                                .ToList()
                        })
                        .ToList();

                    return new StartQuizResponseDto
                    {
                        SessionId = activeSession.Id,
                        StartTime = activeSession.StartTime,
                        TimeLimitSeconds = activeSession.TimeLimitSeconds,
                        Questions = existingQuestionDtos
                    };
                }
            }

            // Check if enough active questions exist
            var activeQuestionsCount =
                await _unitOfWork.QuestionRepository
                    .GetActiveQuestionsCountAsync();

            if (activeQuestionsCount <
                _quizSettings.NumberOfQuestions) {
                throw new DomainException(
                    $"Not enough active questions. Required: {_quizSettings.NumberOfQuestions}, Available: {activeQuestionsCount}");
            }

            // Get random questions
            var questions =
                await _unitOfWork.QuestionRepository
                    .GetRandomActiveQuestionsAsync(
                        _quizSettings.NumberOfQuestions);

            // Create new quiz session
            var timeLimitSeconds =
                _quizSettings.TimeLimitMinutes * 60;

            var session = new QuizSession
            {
                UserId = userGuid,
                StartTime = DateTime.UtcNow,
                TimeLimitSeconds = timeLimitSeconds,
                Status = QuizStatus.InProgress
            };

            // Attach questions to the session
            foreach (var question in questions) {
                session.QuizSessionQuestions.Add(
                    new QuizSessionQuestion
                    {
                        QuestionId = question.Id,
                        IsCorrect = null
                    });
            }

            await _unitOfWork.QuizSessionRepository
                .AddAsync(session);

            await _unitOfWork.SaveChangesAsync();

            // Shuffle question options
            var rng = new Random();  // <-- تغيير الاسم من random إلى rng

            var questionDtos = questions
                .Select(q => new QuizQuestionDto
                {
                    Id = q.Id,
                    Text = q.Text,
                    Options = q.Options
                        .OrderBy(_ => rng.Next())  // استخدام rng بدلاً من random
                        .Select(o => new QuizOptionDto
                        {
                            Id = o.Id,
                            Text = o.Text
                        })
                        .ToList()
                })
                .ToList();

            return new StartQuizResponseDto
            {
                SessionId = session.Id,
                StartTime = session.StartTime,
                TimeLimitSeconds = timeLimitSeconds,
                Questions = questionDtos
            };
        }

        public async Task<QuizResultDto> SubmitQuizAsync(
            string userId,
            SubmitQuizDto dto) {
            var userGuid = Guid.Parse(userId);

            // Get session with questions
            var session =
                await _unitOfWork.QuizSessionRepository
                    .GetByIdWithQuestionsAsync(
                        dto.QuizSessionId);

            if (session == null) {
                throw new DomainException(
                    "Quiz session not found.");
            }

            // Ensure session belongs to the current user
            if (session.UserId != userGuid) {
                throw new UnauthorizedAccessException(
                    "Unauthorized access.");
            }

            // Ensure session is still active
            if (session.Status != QuizStatus.InProgress) {
                throw new DomainException(
                    "Quiz session already completed.");
            }

            // Validate quiz time
            var now = DateTime.UtcNow;

            var elapsedSeconds =
                (now - session.StartTime).TotalSeconds;

            var allowedSeconds =
                session.TimeLimitSeconds +
                _quizSettings.GraceSeconds;

            // Expire session if time exceeded
            if (elapsedSeconds > allowedSeconds) {
                session.Status = QuizStatus.Expired;
                session.EndTime = now;

                _unitOfWork.QuizSessionRepository
                    .Update(session);

                await _unitOfWork.SaveChangesAsync();

                throw new DomainException(
                    "Quiz time expired.");
            }

            // Calculate score
            int score = 0;

            foreach (var sessionQuestion
                     in session.QuizSessionQuestions) {
                var answer = dto.Answers
                    .FirstOrDefault(a =>
                        a.QuestionId ==
                        sessionQuestion.QuestionId);

                if (answer?.SelectedOptionId != null) {
                    sessionQuestion.SelectedOptionId =
                        answer.SelectedOptionId;

                    var correctOption =
                        sessionQuestion.Question.Options
                            .FirstOrDefault(o => o.IsCorrect);

                    sessionQuestion.IsCorrect =
                        correctOption?.Id ==
                        answer.SelectedOptionId;

                    if (sessionQuestion.IsCorrect == true) {
                        score++;
                    }
                }
                else {
                    sessionQuestion.IsCorrect = false;
                }
            }

            // Update session result
            session.Score = score;
            session.EndTime = now;
            session.Status = QuizStatus.Completed;

            _unitOfWork.QuizSessionRepository
                .Update(session);

            await _unitOfWork.SaveChangesAsync();

            return BuildResultDto(session);
        }

        public async Task<QuizResultDto> GetResultAsync(
            string userId,
            Guid sessionId) {
            var userGuid = Guid.Parse(userId);

            var session =
                await _unitOfWork.QuizSessionRepository
                    .GetByIdWithQuestionsAsync(sessionId);

            if (session == null) {
                throw new DomainException(
                    "Quiz session not found.");
            }

            if (session.UserId != userGuid) {
                throw new UnauthorizedAccessException(
                    "Unauthorized access.");
            }

            if (session.Status != QuizStatus.Completed) {
                throw new DomainException(
                    "Quiz session not completed yet.");
            }

            return BuildResultDto(session);
        }

        public async Task<PaginatedHistoryDto> GetHistoryAsync(
            string userId,
            int page,
            int pageSize) {
            var userGuid = Guid.Parse(userId);

            var (sessions, totalCount) =
                await _unitOfWork.QuizSessionRepository
                    .GetUserHistoryAsync(
                        userId,
                        page,
                        pageSize);

            var items = sessions
                .Select(s => new QuizHistoryItemDto
                {
                    SessionId = s.Id,
                    StartTime = s.StartTime,
                    Score = s.Score ?? 0,

                    TotalQuestions =
                        _quizSettings.NumberOfQuestions,

                    Percentage = Math.Round(
                        (double)(s.Score ?? 0)
                        / _quizSettings.NumberOfQuestions
                        * 100,
                        1),

                    Grade = CalculateGrade(
                        s.Score ?? 0,
                        _quizSettings.NumberOfQuestions),

                    TimeTakenSeconds =
                        s.EndTime.HasValue
                            ? (int)(s.EndTime.Value -
                                    s.StartTime)
                                .TotalSeconds
                            : 0
                })
                .ToList();

            return new PaginatedHistoryDto
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };
        }

        // =========================
        // Private Helpers
        // =========================

        private QuizResultDto BuildResultDto(
            QuizSession session) {
            var totalQuestions =
                _quizSettings.NumberOfQuestions;

            var score = session.Score ?? 0;

            var percentage = Math.Round(
                (double)score /
                totalQuestions * 100,
                1);

            var questionDtos =
                session.QuizSessionQuestions
                    .Select(sq => {
                        var correctOption =
                            sq.Question.Options
                                .FirstOrDefault(
                                    o => o.IsCorrect);

                        return new QuizResultQuestionDto
                        {
                            QuestionId = sq.QuestionId,
                            QuestionText = sq.Question.Text,

                            SelectedOptionText =
                                sq.SelectedOption?.Text,

                            CorrectOptionText =
                                correctOption?.Text
                                ?? string.Empty,

                            IsCorrect =
                                sq.IsCorrect ?? false
                        };
                    })
                    .ToList();

            return new QuizResultDto
            {
                SessionId = session.Id,
                Score = score,
                TotalQuestions = totalQuestions,
                Percentage = percentage,

                Grade = CalculateGrade(
                    score,
                    totalQuestions),

                TimeTakenSeconds =
                    session.EndTime.HasValue
                        ? (int)(session.EndTime.Value -
                                session.StartTime)
                            .TotalSeconds
                        : 0,

                StartTime = session.StartTime,

                EndTime =
                    session.EndTime ??
                    DateTime.UtcNow,

                Questions = questionDtos
            };
        }

        private static string CalculateGrade(
            int score,
            int total) {
            var percentage =
                (double)score / total * 100;

            return percentage switch
            {
                >= 90 => "Excellent",
                >= 70 => "Good",
                >= 50 => "Average",
                _ => "Needs Improvement"
            };
        }
    }
}
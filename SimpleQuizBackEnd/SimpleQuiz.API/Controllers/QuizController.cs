using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleQuiz.Application.Features.Auth.Interfaces;
using SimpleQuiz.Application.Features.Quiz.DTOs;
using SimpleQuiz.Application.Features.Quiz.Interfaces;
using System.Security.Claims;

namespace SimpleQuiz.API.Controllers {
    [ApiController]
    [Route("api/quiz")]
    [Authorize(Roles = "Student,Admin")]
    public class QuizController : ControllerBase {
        private readonly IQuizService _quizService;
        private readonly IAuthService _authService;

        public QuizController(IQuizService quizService, IAuthService authService) {
            _quizService = quizService;
            _authService = authService;
        }

        // GET /api/quiz/dashboard
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard() {
            // Use the custom 'uid' claim — MapInboundClaims=false means ClaimTypes.NameIdentifier is not populated
            var userId = User.FindFirstValue("uid")!;
            var result = await _quizService.GetDashboardAsync(userId);
            // Fetch the first name from the database via the auth service
            var profile = await _authService.GetProfileAsync(userId);
            result.FirstName = profile.FirstName;
            return Ok(result);
        }


        // POST /api/quiz/start
        [HttpPost("start")]
        public async Task<IActionResult> StartQuiz() {
            var userId = User.FindFirstValue("uid")!;
            var result = await _quizService.StartQuizAsync(userId);
            return Ok(result);
        }

        // POST /api/quiz/submit
        [HttpPost("submit")]
        public async Task<IActionResult> SubmitQuiz([FromBody] SubmitQuizDto dto) {
            var userId = User.FindFirstValue("uid")!;
            var result = await _quizService.SubmitQuizAsync(userId, dto);
            return Ok(result);
        }

        // GET /api/quiz/history?page=1&pageSize=10
        [HttpGet("history")]
        public async Task<IActionResult> GetHistory(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10) {
            
            // Prevent SQL offset exceptions if frontend sends invalid pagination
            page = Math.Max(1, page);
            pageSize = Math.Max(1, pageSize);

            var userId = User.FindFirstValue("uid")!;
            var result = await _quizService.GetHistoryAsync(userId, page, pageSize);
            return Ok(result);
        }

        // GET /api/quiz/{id}/result
        [HttpGet("{id}/result")]
        public async Task<IActionResult> GetResult(Guid id) {
            var userId = User.FindFirstValue("uid")!;
            var result = await _quizService.GetResultAsync(userId, id);
            return Ok(result);
        }
    }
}
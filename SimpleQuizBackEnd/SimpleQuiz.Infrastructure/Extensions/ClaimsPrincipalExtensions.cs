using System.Security.Claims;

namespace SimpleQuiz.Infrastructure.Extensions {

    public static class ClaimsPrincipalExtensions {
    // Guid Parse Helper Method:
        public static Guid GetUserId(this ClaimsPrincipal user) {
            var value = user.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(value, out var userId))
                throw new UnauthorizedAccessException();

            return userId;
        }
    }
}
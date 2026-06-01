
using SimpleQuiz.Domain.DomainException;
using System.Net;
using System.Text.Json;

namespace SimpleQuiz.API.Middlewares {
    public class GlobalExceptionMiddleware {

        // ---------------------------- Middleware constructor  ---------------------------
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger; // Logger for logging exceptions

        // Constructor to initialize the middleware
        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger) {
            _next = next;
            _logger = logger;
        }



        // ---------------------------- Middleware invocation  ---------------------------
        // InvokeAsync method is called for each HTTP request
        public async Task InvokeAsync(HttpContext context) {
            try {
                await _next(context); // Call the next middleware in the pipeline
            }
            catch (DomainException ex) {
                _logger.LogWarning("Domain exception: {Message}", ex.Message); // Log domain exceptions as warnings
                await WriteErrorResponse(context, HttpStatusCode.BadRequest, ex.Message);
            }
            catch (UnauthorizedAccessException ex) {
                _logger.LogWarning("Unauthorized: {Message}", ex.Message); // Log unauthorized access as warnings
                await WriteErrorResponse(context, HttpStatusCode.Unauthorized, "Unauthorized access.");

            }
            catch (Exception ex) {
                _logger.LogError(ex, "An unexpected error occurred: {Message}", ex.Message); // Log unexpected exceptions as errors
                await WriteErrorResponse(context, HttpStatusCode.InternalServerError, "An unexpected error occurred. Please try again later.");
            }
        }


        // ---------------------------- Helper method to write error response  ---------------------------
        // WriteErrorResponse method to send a JSON response with the error message and status code
        private async Task WriteErrorResponse(HttpContext context, HttpStatusCode statusCode, string message) {

            context.Response.ContentType = "application/json"; // Set response content type to JSON
            context.Response.StatusCode = (int)statusCode; // Set the HTTP status code

            // ProblemDetails format — Standard RFC 
            var response = new
            {
                status = (int)statusCode,
                title = message,
                traceId = context.TraceIdentifier // Include the trace identifier
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response)); // Write the JSON response

        }

     
    }
}

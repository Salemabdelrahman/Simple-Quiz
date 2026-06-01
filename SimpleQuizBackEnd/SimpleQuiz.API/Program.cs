using Microsoft.OpenApi;
using SimpleQuiz.API.Middlewares;
using SimpleQuiz.Infrastructure.Extensions;
using SimpleQuiz.Infrastructure.Persistence;

namespace SimpleQuiz.API {
    public class Program {
        public static async Task Main(string[] args) {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            // Swagger/OpenAPI configuration with JWT Bearer security (Swashbuckle 10.x / Microsoft.OpenApi v2+)
            builder.Services.AddSwaggerGen(c => {
                c.SwaggerDoc("v1", new() { 
                    Title = "SimpleQuiz API", 
                    Version = "v1",
                    Description = "Simple Quiz API with JWT Authentication"
                });

                // Add JWT Bearer security definition for Swagger UI
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT token. The 'Bearer' prefix is added automatically."
                });

                // Apply JWT security requirement globally (Swashbuckle 10 delegate-based API)
                c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement {
                    [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
                });
            });

            // DependencyInjection
            builder.Services.AddInfrastructure(builder.Configuration);

            // CORS — Allowing the Angular App to communicate with the API
            builder.Services.AddCors(options => {
                options.AddPolicy("AllowAngular", policy => {
                    policy.WithOrigins("http://localhost:4200")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            using (var scope = app.Services.CreateScope()) {
                var context = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();
                await SimpleQuiz.Infrastructure.Persistence.SeedData
                    .QuestionSeeder.SeedAsync(context);
            }

            // ======== Middleware Pipeline ========
            if (app.Environment.IsDevelopment()) {
                app.UseSwagger();
                app.UseSwaggerUI(c => {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "SimpleQuiz API V1");
                    c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
                });
            }

            // Global Exceptions Handling Middleware
            app.UseMiddleware<GlobalExceptionMiddleware>();

            app.UseCors("AllowAngular");
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}

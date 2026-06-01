
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SimpleQuiz.Application.Common.DTOs;
using SimpleQuiz.Application.Features.Auth.Interfaces;
using SimpleQuiz.Application.Interfaces;
using SimpleQuiz.Domain.Entities;
using SimpleQuiz.Infrastructure.Identity;
using SimpleQuiz.Infrastructure.Persistence;
using SimpleQuiz.Infrastructure.Repositories;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;


using SimpleQuiz.Application.Features.Quiz.Interfaces;
using SimpleQuiz.Infrastructure.Services;


namespace SimpleQuiz.Infrastructure.Extensions {
    public static class DependencyInjection {

        // Extension method to register infrastructure services with the dependency injection container
        public static IServiceCollection AddInfrastructure(
               this IServiceCollection services,
               IConfiguration configuration) {
            // ---------------------------- Infrastructure Services Registration ---------------------------
            // 1. DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));

            // ---------------------------- 2. Identity Services Registration ---------------------------
            // 2. Registration ASP.NET Identity
            services.AddIdentity<ApplicationUser, ApplicationRole>(options => {
                // Password Policy - enforce strong passwords
                options.Password.RequireDigit = true;           // One or more digits
                options.Password.RequireUppercase = true;       // One or more uppercase letters
                options.Password.RequireNonAlphanumeric = true; // One or more special characters
                options.Password.RequiredLength = 8;            // Minimum length of 8 characters

                // User Settings
                options.User.RequireUniqueEmail = true;         // Email must be unique

            })
                .AddEntityFrameworkStores<AppDbContext>()        // Use AppDbContext for Identity storage
                .AddDefaultTokenProviders();                    // Add token providers for password reset, email confirmation, etc.


            // ----------------------------- 3. Application Settings Registration ---------------------------
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings")); // Bind JwtSettings from configuration



            // ----------------------------- 4. Custom Services Registration ---------------------------
            //Quiz Settings 
            services.Configure<QuizSettings>(configuration.GetSection("QuizSettings")); // Bind QuizSettings from configuration

            // ----------------------------- 5. Authentication and Authorization Registration ---------------------------
            // JWT Authentication
            var jwtSettings = configuration
                .GetSection("JwtSettings")
                .Get<JwtSettings>()
                ?? throw new InvalidOperationException("JWT Settings are missing.");

            // ------------------------------ 5.1 Authorization Configuration ---------------------------
            services.AddAuthorization();

            // ----------------------------- 6. Authentication Configuration ---------------------------
            services.AddAuthentication(options => {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
                {
                    options.SaveToken = true; // Save the token in the HttpContext for later retrieval
                    options.MapInboundClaims = false; // Don't map claims for JWT - keep them as-is

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = jwtSettings.Issuer,
                        ValidAudience = jwtSettings.Audience,

                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),

                        ClockSkew = TimeSpan.FromSeconds(5), // Allow 5 seconds clock skew

                        RequireExpirationTime = true,
                        RequireSignedTokens = true,
                        RoleClaimType = "role"
                    };

                    // Events for debugging token validation
                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<JwtBearerEvents>>();
                            var token = context.Token ?? "No token found";
                            logger.LogInformation("Token received: {TokenLength} characters", 
                                token.Length);
                            return Task.CompletedTask;
                        },
                        OnTokenValidated = context =>
                        {
                            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<JwtBearerEvents>>();
                            var claims = context.Principal?.Claims.Select(c => $"{c.Type}={c.Value}") 
                                ?? Enumerable.Empty<string>();
                            logger.LogInformation("Token validated. Claims: {Claims}", 
                                string.Join(", ", claims));
                            return Task.CompletedTask;
                        },
                        OnChallenge = context =>
                        {
                            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<JwtBearerEvents>>();
                            logger.LogWarning("Authentication challenge. Error: {Error}, Description: {Description}", 
                                context.Error ?? "NoError", 
                                context.ErrorDescription ?? "NoDescription");

                            // Don't prevent default response - let it go through with proper error
                            return Task.CompletedTask;
                        },
                        OnAuthenticationFailed = context =>
                        {
                            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<JwtBearerEvents>>();
                            logger.LogError(context.Exception, 
                                "Authentication failed: {ExceptionType} - {Message}", 
                                context.Exception?.GetType().Name,
                                context.Exception?.Message);
                            return Task.CompletedTask;
                        }
                    };
                });

            // ------------------------------ 7. Repositories and Services Registration ---------------------------
            // Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // ------------------------------- 8. // Auth Service Registration ---------------------------
            // Auth Service
            services.AddScoped<IAuthService, AuthService>();

            // ------------------------------- 9. Quiz Service Registration ---------------------------
            services.AddScoped<IQuizService, QuizService>();


            return services;
        }
    }
}

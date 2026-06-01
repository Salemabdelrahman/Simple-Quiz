

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SimpleQuiz.Domain.Entities;

namespace SimpleQuiz.Infrastructure.Persistence
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid> {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


        // DbSet properties for your entities
        public DbSet<Question> Questions => Set<Question>();

        public DbSet<QuestionOption> QuestionOptions => Set<QuestionOption>();

        public DbSet<QuizSession> QuizSessions => Set<QuizSession>();

        public DbSet<QuizSessionQuestion> QuizSessionQuestions => Set<QuizSessionQuestion>();

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder); // Call the base method to ensure Identity configurations are applied

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly); // Apply all configurations from the current assembly (where AppDbContext is located)

            SeedAdminRole(modelBuilder); // Seed the admin role and user
        }

        private static void SeedAdminRole(ModelBuilder modelBuilder) {
            modelBuilder.Entity<ApplicationRole>().HasData(
                new ApplicationRole
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = "11111111-1111-1111-1111-111111111111"
                },
                new ApplicationRole
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "Student",
                    NormalizedName = "STUDENT",
                    ConcurrencyStamp = "22222222-2222-2222-2222-222222222222" 
                }
            );
        }




    }
}

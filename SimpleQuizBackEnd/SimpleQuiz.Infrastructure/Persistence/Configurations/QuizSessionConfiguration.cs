
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleQuiz.Domain.Entities;
using SimpleQuiz.Domain.Enums;

namespace SimpleQuiz.Infrastructure.Persistence.Configurations {
    public class QuizSessionConfiguration : IEntityTypeConfiguration<QuizSession> {
        public void Configure(EntityTypeBuilder<QuizSession> builder) {
            builder.ToTable("QuizSessions");
            builder
                .HasKey(qs => qs.Id);

            builder.Property(qs => qs.StartTime)
                .IsRequired();

            builder.Property(qs => qs.UserId)
                .IsRequired();

            builder.Property(qs => qs.TimeLimitSeconds)
                .IsRequired();

            builder.Property(qs => qs.Status)
                .IsRequired()
                .HasConversion<int>()
                .HasDefaultValue(QuizStatus.InProgress);

            builder.Property(qs => qs.Score)
                .IsRequired(false); // Score can be null until the quiz is completed

            builder.Property(qs => qs.EndTime)
                .IsRequired(false); // EndTime can be null until the quiz is completed


            // Configure the relationship with QuizSessionQuestion
            builder.HasMany(qs => qs.QuizSessionQuestions)
               .WithOne(qsq => qsq.QuizSession)
               .HasForeignKey(qsq => qsq.QuizSessionId)
               .OnDelete(DeleteBehavior.Cascade); // When a QuizSession is deleted, its related QuizSessionQuestions will also be deleted
            builder.HasOne(qs => qs.User)
                   .WithMany(u => u.QuizSessions)
                   .HasForeignKey(qs => qs.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(qs => new { qs.UserId, qs.Status })
                   .HasDatabaseName("IX_QuizSession_UserId_Status");

        }
    }
}

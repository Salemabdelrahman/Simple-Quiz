
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleQuiz.Domain.Entities;

namespace SimpleQuiz.Infrastructure.Persistence.Configurations {
    public class QuizSessionQuestionConfiguration : IEntityTypeConfiguration<QuizSessionQuestion> {
        public void Configure(EntityTypeBuilder<QuizSessionQuestion> builder) {
            
            builder.ToTable("QuizSessionQuestions");

            builder.HasKey(qsq => qsq.Id);

            builder.Property(qsq => qsq.SelectedOptionId)
                .IsRequired(false); // Allow null for unanswered questions

            builder.Property(qsq => qsq.IsCorrect)
                .IsRequired(false); // Allow null until the question is answered

            builder.HasIndex(qsq => qsq.QuizSessionId)
                .HasDatabaseName("IX_QSQ_QuizSessionId");


            // Configure relationships with QuizSession and Question
            builder.HasOne(qsq => qsq.QuizSession)
           .WithMany(qs => qs.QuizSessionQuestions)
           .HasForeignKey(qsq => qsq.QuizSessionId)
           .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(qsq => qsq.Question)
                .WithMany()
                .HasForeignKey(qsq => qsq.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(qsq => qsq.SelectedOption)
                .WithMany()
                .HasForeignKey(qsq => qsq.SelectedOptionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

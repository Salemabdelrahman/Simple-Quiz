
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleQuiz.Domain.Entities;

namespace SimpleQuiz.Infrastructure.Persistence.Configurations {
    public class QuestionOptionConfiguration : IEntityTypeConfiguration<QuestionOption> {
        public void Configure(EntityTypeBuilder<QuestionOption> builder) {

            builder.ToTable("QuestionOptions"); // Table name in the database

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Text)
                .IsRequired()
                .HasMaxLength(500); // Assuming a max length for the option text

            builder.Property(x => x.IsCorrect)
                .IsRequired()
                .HasDefaultValue(false); // Default value for IsCorrect
        }
    }
}

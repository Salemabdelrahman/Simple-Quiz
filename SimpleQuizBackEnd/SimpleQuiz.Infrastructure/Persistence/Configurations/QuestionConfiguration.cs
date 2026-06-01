using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleQuiz.Domain.Entities;

namespace SimpleQuiz.Infrastructure.Persistence.Configurations {
    public class QuestionConfiguration : IEntityTypeConfiguration<Question> {
        public void Configure(EntityTypeBuilder<Question> builder) {

            builder.ToTable("Questions"); // Table name in the database

            builder.HasKey(q => q.Id); // Primary key

            builder.Property(q => q.Text)
                .IsRequired()
                .HasMaxLength(1000); // Set max length for Title and make it required

            builder.Property(q => q.Type)
                .IsRequired()
                .HasConversion<int>(); // Store enum as int

            builder.Property(q => q.Difficulty)
                .IsRequired()
                .HasConversion<int>(); // Store enum as int

            builder.Property(q => q.IsActive)
                .HasDefaultValue(true); // Set default value for IsActive to true

            builder.HasIndex(q => q.IsActive)
                .HasDatabaseName("IX_Question_IsActive");

            // The extra dot has been removed here
            builder.HasMany(q => q.Options)
                .WithOne(o => o.Question)
                .HasForeignKey(o => o.QuestionId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete options when a question is deleted

        }
    }
}

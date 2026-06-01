using System.ComponentModel.DataAnnotations;

namespace SimpleQuiz.Application.Features.Auth.DTOs {
    public class UpdateProfileDto {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
    }
}
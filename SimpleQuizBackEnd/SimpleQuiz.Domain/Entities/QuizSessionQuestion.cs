using SimpleQuiz.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SimpleQuiz.Domain.Entities
{
    public class QuizSessionQuestion : BaseEntity
    {
        public Guid QuizSessionId { get; set; }
        public Guid QuestionId { get; set; } // FK For Question
        public Guid? SelectedOptionId { get; set; }
        public bool? IsCorrect { get; set; } // computed on submit

        // Navigation Properties
        public QuizSession QuizSession { get; set; } = null!;
        public Question Question { get; set; } = null!;
        public QuestionOption? SelectedOption { get; set; }
    }
}

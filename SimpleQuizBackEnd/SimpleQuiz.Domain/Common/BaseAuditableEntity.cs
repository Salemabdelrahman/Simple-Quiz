using System;
using System.Collections.Generic;
using System.Text;

namespace SimpleQuiz.Domain.Common
{
    public abstract class BaseAuditableEntity : BaseEntity
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow; // nullable Not Error

    }
}

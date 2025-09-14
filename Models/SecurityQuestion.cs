using System;
using System.Collections.Generic;

namespace HCS_Scaffolded_Entities.Models;

public partial class SecurityQuestion
{
    public int SecurityQuestionId { get; set; }

    public string QuestionText { get; set; } = null!;

    public virtual ICollection<UserSecurityQuestion> UserSecurityQuestions { get; set; } = new List<UserSecurityQuestion>();
}

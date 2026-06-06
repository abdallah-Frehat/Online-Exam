using System;
using System.Collections.Generic;

namespace OnlineExam.UI.DBEntities;

public partial class StudentQuestion
{
    public int StudentQuestionId { get; set; }

    public int QuestionId { get; set; }

    public int StudentId { get; set; }

    public string Answer { get; set; } = null!;

    public virtual Question Question { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}

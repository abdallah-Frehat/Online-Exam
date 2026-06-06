using System;
using System.Collections.Generic;

namespace OnlineExam.UI.DBEntities;

public partial class Question
{
    public int QuestionId { get; set; }

    public string QuestionName { get; set; } = null!;

    public string Answer01 { get; set; } = null!;

    public string Answer02 { get; set; } = null!;

    public string Answer03 { get; set; } = null!;

    public string CorrectAnswer { get; set; } = null!;

    public decimal Mark { get; set; }

    public int TeacherId { get; set; }

    public virtual ICollection<StudentQuestion> StudentQuestions { get; set; } = new List<StudentQuestion>();

    public virtual Teacher Teacher { get; set; } = null!;
}

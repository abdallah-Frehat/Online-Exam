namespace OnlineExam.UI.Models
{
    public class QuestionModel
    {
        public int QuestionId { get; set; }

        public string QuestionName { get; set; }

        public string  Answer01 { get; set; }

        public string Answer02 { get; set; }

        public string Answer03 { get; set; }

        public int CorrectAnswer { get; set; }

        public int TeacherId { get; set; }

        public string AnswerQuestion01 { get; set; }

        public string AnswerQuestion02 { get; set; }

        public string AnswerQuestion03 { get; set; }



    }

    public class QuestionAnswers
    {
        public int QuestionId { get; set;}
        public string SelectedAnswer { get; set; }
    }
}

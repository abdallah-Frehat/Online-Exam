using Microsoft.AspNetCore.Mvc;
using OnlineExam.UI.Models;

namespace OnlineExam.UI.Controllers
{
    public class QuestionController : Controller
    {
        DBEntities.HopeOnlineExamContext _cotext = new DBEntities.HopeOnlineExamContext();
        public IActionResult Add()
        {
            ViewBag.Teachers = _cotext.Teachers.ToList();

            return View();
        }

        public IActionResult AddNewQuestion(Models.QuestionModel questionModel)
        {
            DBEntities.Question question = new DBEntities.Question();

            question.QuestionName = questionModel.QuestionName;
            question.Answer01 = questionModel.Answer01;
            question.Answer02 = questionModel.Answer02; 
            question.Answer03 = questionModel.Answer03;
            question.CorrectAnswer = questionModel.CorrectAnswer.ToString();
            question.TeacherId = questionModel.TeacherId;

            _cotext.Questions.Add(question);
            _cotext.SaveChanges();

            return View();
        }

        public IActionResult GetAllQuestions(int Id)
        {
            List<int> lstIds = _cotext.Teachers.Where(x => x.CourseId == Id).Select(x => x.TeacherId).ToList();

            List<Models.QuestionModel> lst = new List<QuestionModel>();

            lst = (from x in _cotext.Questions.Where(x => lstIds.Contains(x.TeacherId)).ToList()
                   select new Models.QuestionModel
                   {
                       QuestionId = x.QuestionId,
                       QuestionName = x.QuestionName,
                       Answer01 = x.Answer01,
                       Answer02 = x.Answer02,
                       Answer03 = x.Answer03,
                       AnswerQuestion01 = "1",
                       AnswerQuestion02 = "2",
                       AnswerQuestion03 = "3",

                   }).ToList();

            return View(lst);
        }

        public IActionResult SubmitExam(List<Models.QuestionAnswers> modelList)
        {

            foreach (Models.QuestionAnswers item in modelList)
            {
                DBEntities.StudentQuestion obj = new DBEntities.StudentQuestion();
                obj.StudentId = 1;
                obj.QuestionId = item.QuestionId;
                obj.Answer = item.SelectedAnswer;

                _cotext.StudentQuestions.Add(obj);
                _cotext.SaveChanges();
            }

            return View(modelList);
        }
    }
}

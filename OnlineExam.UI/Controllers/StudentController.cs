using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace OnlineExam.UI.Controllers
{
    public class StudentController : Controller
    {
        DBEntities.HopeOnlineExamContext context = new DBEntities.HopeOnlineExamContext();

        public IActionResult Add()
        {

            ViewBag.Nationality = context.Nationalities.ToList();

            return View();
        }

        public IActionResult AddNewStudent(Models.StudentModel student)
        {
            DBEntities.Student obj = new DBEntities.Student();
            obj.FullName = student.FullName;
            obj.DateOfBirth = student.DateOfBirth;
            obj.Gender = student.Gender == "true" ? true : false;
            obj.NationalityId = student.NationalityId;  
            obj.Mobile = student.Mobile;

            context.Students.Add(obj);
            context.SaveChanges();

            return RedirectToAction("GetAllStudents");
        }


        public IActionResult GetAllStudents()
        {
            List<Models.StudentModel> lst = new List<Models.StudentModel>();

            lst = (from obj in context.Students.Include(x => x.Nationality)
                   select new Models.StudentModel
                   {
                       StudentId = obj.StundentId,
                       FullName = obj.FullName,
                       DateOfBirth = obj.DateOfBirth,
                       Mobile = obj.Mobile,
                       GenderName = obj.Gender == true ? "Male" : "Female",
                       NationalityName = obj.Nationality != null ? obj.Nationality.NationalityName : "",


                   }).ToList();

            return View(lst);
        }
    }
}

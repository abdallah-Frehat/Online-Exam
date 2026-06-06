using Microsoft.AspNetCore.Mvc;

namespace Hope.UI.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Add()
        {
            return View();
        }


        public IActionResult GetAll()
        {
            DBEntities.HopeJan2026Context context = new DBEntities.HopeJan2026Context();

            List<Models.StudentModel> lst = new List<Models.StudentModel>();

            DateTime now = DateTime.Now;
            DateOnly today = DateOnly.FromDateTime(now);


            lst = (from obj in context.Students.ToList()
                   select new Models.StudentModel
                   {
                       StudentId = obj.StudentId,
                       FirstName = obj.FirstName,
                       LastName = obj.LastName,
                       DateOfBirth = obj.DateOfBirth.HasValue ? obj.DateOfBirth.Value : today,
                       Email = obj.Email,
                       NationalNumber = obj.NationalNumber,
                       UserName = obj.Username,
                   }).ToList();


            return View(lst);
        }


        public IActionResult AddNewStudent(Models.StudentModel studentModel)
        {
            try
            {

           
            DBEntities.HopeJan2026Context context = new DBEntities.HopeJan2026Context();
            DBEntities.Student obj = new DBEntities.Student();

            obj.FirstName = studentModel.FirstName;
            obj.LastName = studentModel.LastName;
            obj.Email = studentModel.Email;
            obj.DateOfBirth = studentModel.DateOfBirth;
            obj.NationalNumber = studentModel.NationalNumber;
            obj.Username = studentModel.UserName;
            obj.IsDeleted = false;

            context.Students.Add(obj);
            context.SaveChanges();

            return RedirectToAction("GetAll");
            }
            catch (Exception ex)
            {

                return RedirectToAction("GetAll");
            }

        }

        public IActionResult Delete(int StdId)
        {
            DBEntities.HopeJan2026Context context = new DBEntities.HopeJan2026Context();

            var result = context.Students.Where(x => x.StudentId == StdId).FirstOrDefault();

            context.Students.Remove(result);
            context.SaveChanges(true);

            return RedirectToAction("GetAll");
        }

        public IActionResult Update(int StdId)
        {
            DBEntities.HopeJan2026Context context = new DBEntities.HopeJan2026Context();
            DBEntities.Student obj = new DBEntities.Student();

            obj = context.Students.Where(x => x.StudentId == StdId).FirstOrDefault();

            Models.StudentModel studentModel = new Models.StudentModel();

            studentModel.StudentId = obj.StudentId;
            studentModel.FirstName = obj.FirstName;
            studentModel.LastName = obj.LastName;
            studentModel.Email = obj.Email;
            studentModel.DateOfBirth = obj.DateOfBirth.Value;
            studentModel.UserName = obj.Username;
            studentModel.NationalNumber = obj.NationalNumber;



            return View(studentModel);
        }

        public IActionResult UpdateStudent(Models.StudentModel studentModel)
        {
            DBEntities.HopeJan2026Context context = new DBEntities.HopeJan2026Context();
            DBEntities.Student obj = new DBEntities.Student();

            obj = context.Students.Where(x => x.StudentId == studentModel.StudentId).FirstOrDefault();


            obj.FirstName = studentModel.FirstName;
            obj.LastName = studentModel.LastName;
            obj.Email = studentModel.Email;
            obj.DateOfBirth = studentModel.DateOfBirth;
            obj.NationalNumber = studentModel.NationalNumber;
            obj.Username = studentModel.UserName;
            obj.IsDeleted = false;

              context.SaveChanges();

            return RedirectToAction("GetAll");


        }
    }
}

using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFramework
{
    public class CRUDOperation
    {
        public void CustomSelect()
        {
            HopeJan2026Entities entities = new HopeJan2026Entities();


           // var xx = entities.Students.ToList().OrderBy(x => x.FirstName).ToList();
           // var xxx = entities.Students.ToList().OrderByDescending(x => x.FirstName).ToList();
           // double xxxx = entities.StudentTeachers.ToList().Average(x => x.Mark.Value);
           // int yy = entities.StudentTeachers.ToList().Sum(x => x.Mark.Value);
           // //var yyy = entities.Students.ToList();
           // //var yyyy = yyy.Reverse();
           // var yyy = entities.Students.Where(x => x.FirstName.Contains("AA")).ToList();


           // var update1 = entities.Students.Where(x => x.StudentId == 2).FirstOrDefault();
           // if(update1 != null)
           // {
           //     update1.FirstName = "Ayat";
           //     entities.SaveChanges();
           // }





           // var ListStudentTeacher = entities.StudentTeachers.ToList().Where(x => x.StudentId == 1).ToList();

           // foreach (var item in ListStudentTeacher)
           // {
           //     entities.StudentTeachers.Remove(item);
           //     entities.SaveChanges();
           // }

           //// if(count == 0)
           ////// {
           //     var delete1 = entities.Students.Where(x => x.StudentId == 1).FirstOrDefault();
           //     if (delete1 != null)
           //     {
           //         entities.Students.Remove(delete1);
           //         entities.SaveChanges();
           //     }
           //// }
            

           // var delete2 = entities.Students.Where(x => x.StudentId == 1).FirstOrDefault();
           // if (delete2 != null)
           // {
           //     delete2.IsDeleted = true;
           //     entities.SaveChanges();
           // }



           // var Test1 = entities.Students.Where(x => x.FirstName == "Ahmad11").FirstOrDefault();
           // var Test2 = entities.Students.Where(x => x.FirstName == "Ahmad11").First();

           // var Test3 = entities.Students.Where(x => x.FirstName == "Ahmad11").LastOrDefault();
           // var Test4 = entities.Students.Where(x => x.FirstName == "Ahmad11").Last();



           // var result = entities.Students.ToList().Where(x => x.IsDeleted != true).ToList();

           // var result1 = (from obj in entities.Students
           //                select new
           //                {
           //                    FName = obj.FirstName,
           //                    LName = obj.LastName,
           //                    Email = obj.Email,
           //                    DateOfBirth = obj.DateOfBirth,
           //                    CountryId = obj.CountryId,

           //                }).ToList();

           // List<Student> lstStudent = new List<Student>();
           // lstStudent = (from obj in entities.Students.ToList()
           //               select new Student
           //               {
           //                   FirstName = obj.FirstName,
           //                   LastName = obj.LastName,
           //                   Email = obj.Email,
           //                   DateOfBirth = obj.DateOfBirth

           //               }).ToList();

           // List<AhmadCustomEntity> lst = new List<AhmadCustomEntity>();

           // lst = (from obj in entities.Students.ToList()
           //               select new AhmadCustomEntity
           //               {
           //                   First_Name = obj.FirstName,
           //                   Last_Name = obj.LastName,

           //               }).ToList();

           // var result3 = (from obj in entities.Students.ToList()
           //                join ter in entities.StudentTeachers.ToList() on obj.StudentId equals ter.StudentId
           //                join t in entities.Teachers.ToList() on ter.TeacherId equals t.TeacherId
           //                select new
           //                {
           //                    FirstName = obj.FirstName,
           //                    LastName = obj.LastName,
           //                    TeacherName = t.FullName,
           //                    Mark = ter.Mark

           //                }).ToList();


            var result4 = (from obj in entities.Students.Include(obj => obj.StudentTeachers).ToList()
                           select new
                           {
                               FirstName = obj.FirstName,
                               Mark = obj.StudentTeachers.FirstOrDefault() != null ? obj.StudentTeachers.FirstOrDefault().Mark : 0,

                           }).ToList();
                           
           







            //Student obj = new Student();

            //obj.FirstName = "Ahmad";
            //obj.LastName = "Saleh";
            //obj.DateOfBirth= DateTime.Now;
            //obj.CountryId = 1;
            //obj.NationalNumber = "985698797987988";
            //obj.Email = "Test@test.com";
            //obj.Username = "TestUser";

            //entities.Students.Add(obj);
            //entities.SaveChanges();

        }

        public class AhmadCustomEntity
        {
            public string First_Name { get; set; }
            public string Last_Name { get; set; }
        }
    }
}

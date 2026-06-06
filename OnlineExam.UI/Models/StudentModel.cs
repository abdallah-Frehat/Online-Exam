using System.ComponentModel.DataAnnotations;

namespace OnlineExam.UI.Models
{
    public class StudentModel
    {
        public int StudentId { get; set; }

        [Required(AllowEmptyStrings =false, ErrorMessage ="This field is required")]
        public string FullName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
        public DateOnly DateOfBirth { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
        public string Gender { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
        public int NationalityId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
        public string Mobile { get; set; }

        public string NationalityName { get; set; }

        public string GenderName { get; set; }
    }

 
}

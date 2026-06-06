using System.ComponentModel.DataAnnotations;

namespace Hope.UI.Models
{
    public class StudentModel
    {
        public int StudentId { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
        public string FirstName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
        public string LastName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
        public DateOnly DateOfBirth { get; set; }

        public string NationalNumber { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
        [RegularExpression(@"^[\w\.\-]+@([\w\-]+\.)+[\w\-]{2,4}$", ErrorMessage = "Email must be a correct format xx@xx.xx")]
        public string Email { get; set; }

        public string UserName { get; set; }
    }
}

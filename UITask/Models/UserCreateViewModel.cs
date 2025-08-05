using System.ComponentModel.DataAnnotations;

namespace UITask.Models
{
    public class UserCreateViewModel
    {
        [Required,RegularExpression(@"^[a-zA]+$",ErrorMessage ="Only alphabats allowed")]
        public string Name { get; set; }

        [Required,EmailAddress,RegularExpression(@"^\s+$", ErrorMessage = "No white space allow")]
        public string Email { get; set; }

        [Required,RegularExpression(@"^\d{10}$",ErrorMessage = "Must Be 10 Digit")]
        public string MobileNumber { get; set; }
        [Required]
        public string Gender { get; set; }

        [Required, RegularExpression(@"^\s+$", ErrorMessage = "No white space allow")]
        public string Address { get; set; }

        [Required]
        public string fileupload { get; set; }

    }
}

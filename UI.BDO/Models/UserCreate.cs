using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace UI.BDO.Models
{
    public class UserCreate
    {
        [Required(ErrorMessage = "Name is required")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Only alphabets allowed, no spaces.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [RegularExpression(@"^\S+$", ErrorMessage = "No whitespace allowed")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mobile number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Must be exactly 10 digits")]
        public string MobileNumber { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [RegularExpression(@"^\S.*$", ErrorMessage = "Address should not start with whitespace")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Image is required")]
        public string FileUpload { get; set; } 

        public int UserId { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

        

    }
}

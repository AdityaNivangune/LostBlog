using System.ComponentModel.DataAnnotations;

namespace LostBlog.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Email is a Required Field")]
        [EmailAddress(ErrorMessage = "Email must be in proper format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is a Required Field")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Compare("Password", ErrorMessage = "Password doesn't match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}

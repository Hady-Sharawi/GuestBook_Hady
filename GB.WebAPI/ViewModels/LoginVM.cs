using System.ComponentModel.DataAnnotations;

namespace GB.WebAPI.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Enter UserName")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Enter Password")]
        public string Password { get; set; }
    }
}

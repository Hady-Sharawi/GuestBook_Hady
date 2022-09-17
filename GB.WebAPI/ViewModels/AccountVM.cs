using System.ComponentModel.DataAnnotations;

namespace GB.WebAPI.ViewModels
{
    public class AccountVM
    {
        [Required(ErrorMessage = "Enter UserName")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Enter Password")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Enter Your Name")]
        public string FullName { get; set; }
    }
}

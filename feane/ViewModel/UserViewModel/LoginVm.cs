using System.ComponentModel.DataAnnotations;

namespace feane.ViewModel.UserViewModel
{
    public class LoginVm
    {
        [Required, MaxLength(256), MinLength(2), EmailAddress]
        public string Email { get; set; }
        [Required, MaxLength(256), MinLength(5), DataType(DataType.Password)]
        public string Password { get; set; }
    }
}

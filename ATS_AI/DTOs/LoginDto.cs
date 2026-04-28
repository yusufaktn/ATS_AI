using System.ComponentModel.DataAnnotations;

namespace ATS_AI.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage ="E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage ="geçerli e-posta adresi giriniz.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
            
    }
}
    
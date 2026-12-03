
using System.ComponentModel.DataAnnotations;

namespace HermesExpress.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Введите электронную почту")]
        [EmailAddress(ErrorMessage = "Некорректная почта")]
        [Display(Name = "Электронная почта")]
        public string Email { get; set; } = string.Empty;
    }
}

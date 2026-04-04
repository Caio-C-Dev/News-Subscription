using System.ComponentModel.DataAnnotations;

namespace News.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Informe e-mail ou CPF/CNPJ")]
        [Display(Name = "E-mail ou CPF/CNPJ")]
        public string Login { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a senha")]
        [Display(Name = "Senha")]
        public string Password { get; set; } = string.Empty;
    }
}

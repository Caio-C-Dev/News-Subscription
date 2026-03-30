using System.ComponentModel.DataAnnotations;

namespace News.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Informe o e-mail")]
        [EmailAddress(ErrorMessage = "Informe um e-mail valido")]
        public string Email { get; set; } = string.Empty;
    }
}

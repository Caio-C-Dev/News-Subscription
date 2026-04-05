using System.ComponentModel.DataAnnotations;

namespace News.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Informe o e-mail")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o CPF/CNPJ")]
        [CpfCnpj(ErrorMessage = "Informe um CPF/CNPJ válido")]
        [StringLength(20, ErrorMessage = "CPF/CNPJ deve ter no máximo 20 caracteres")]
        [Display(Name = "CPF/CNPJ")]
        public string CpfCnpj { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o nome")]
        [StringLength(150, ErrorMessage = "Nome deve ter no máximo 150 caracteres")]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Telefone deve ter no máximo 20 caracteres")]
        [Display(Name = "Telefone")]
        public string? Telefone { get; set; }

        [Required(ErrorMessage = "Informe a senha")]
        [StringLength(255, ErrorMessage = "Senha deve ter no máximo 255 caracteres")]
        [Display(Name = "Senha")]
        public string Senha { get; set; } = string.Empty;

        [StringLength(10, ErrorMessage = "Sexo deve ter no máximo 10 caracteres")]
        [Display(Name = "Sexo")]
        public string? Sexo { get; set; }

        [Display(Name = "Ativo")]
        public bool Ativo { get; set; } = true;
    }
}

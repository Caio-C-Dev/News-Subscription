using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace News.Models.ViewModels
{
    public class EmailOrCpfAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is string login)
            {
                login = login.Trim();
                if (string.IsNullOrWhiteSpace(login))
                {
                    return new ValidationResult("Informe e-mail ou CPF/CNPJ");
                }

                // Check if it's a valid email
                if (Regex.IsMatch(login, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase))
                {
                    return ValidationResult.Success;
                }

                // Check if it's a valid CPF or CNPJ (digits only, 11 or 14 digits)
                var digitsOnly = Regex.Replace(login, @"[^\d]", "");
                if (digitsOnly.Length == 11 || digitsOnly.Length == 14)
                {
                    return ValidationResult.Success;
                }

                return new ValidationResult("Informe um e-mail válido ou CPF/CNPJ válido");
            }

            return new ValidationResult("Campo inválido");
        }
    }
}
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace News.Models.ViewModels
{
    public class CpfCnpjAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is string cpfCnpj)
            {
                cpfCnpj = cpfCnpj.Trim();
                if (string.IsNullOrWhiteSpace(cpfCnpj))
                {
                    return new ValidationResult("Informe o CPF/CNPJ");
                }

                var digitsOnly = Regex.Replace(cpfCnpj, @"[^\d]", "");
                if (digitsOnly.Length == 11 || digitsOnly.Length == 14)
                {
                    return ValidationResult.Success;
                }

                return new ValidationResult("Informe um CPF/CNPJ válido (11 ou 14 dígitos)");
            }

            return new ValidationResult("Campo inválido");
        }
    }
}
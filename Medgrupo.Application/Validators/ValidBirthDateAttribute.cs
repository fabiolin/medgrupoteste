using System.ComponentModel.DataAnnotations;

namespace Medgrupo.API.Validators
{
    public class ValidBirthDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not DateOnly dataNascimento)
            {
                return new ValidationResult("Data de nascimento inválida");
            }

            var hoje = DateOnly.FromDateTime(DateTime.Today);

            // c. A idade não poderá ser igual a 0
            // d. A data de nascimento não poderá ser maior que a data de hoje
            if (dataNascimento >= hoje)
            {
                return new ValidationResult("A data de nascimento não pode ser maior ou igual à data de hoje");
            }

            // b. O contato deverá ser maior de idade (18 anos)
            var idade = CalcularIdade(dataNascimento, hoje);

            if (idade < 18)
            {
                return new ValidationResult("O contato deve ser maior de idade (18 anos ou mais)");
            }

            return ValidationResult.Success;
        }

        private int CalcularIdade(DateOnly dataNascimento, DateOnly dataReferencia)
        {
            var idade = dataReferencia.Year - dataNascimento.Year;

            if (dataReferencia.Month < dataNascimento.Month ||
                (dataReferencia.Month == dataNascimento.Month && dataReferencia.Day < dataNascimento.Day))
            {
                idade--;
            }

            return idade;
        }
    }
}
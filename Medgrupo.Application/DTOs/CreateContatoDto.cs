using Medgrupo.API.Validators;
    using System.ComponentModel.DataAnnotations;

namespace Medgrupo.API.DTOs.Contato
{
    public class CreateContatoDto
    {
        [Required(ErrorMessage = "O nome é obrigatório")]
        [StringLength(50, ErrorMessage = "O nome deve ter no máximo 50 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data de nascimento é obrigatória")]
        [ValidBirthDate]
        public DateOnly DataNascimento { get; set; }

        [Required(ErrorMessage = "O sexo é obrigatório")]
        [StringLength(1, ErrorMessage = "O sexo deve ter 1 caractere")]
        public string Sexo { get; set; } = string.Empty;
    }
}
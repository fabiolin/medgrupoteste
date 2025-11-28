using System.ComponentModel.DataAnnotations;

namespace Medgrupo.Domain.Entities
{
	public class Contato : BaseEntity
	{
		[StringLength(50)]
		public string Nome { get; set; } = String.Empty;

		public DateOnly DataNascimento { get; set; }

        [StringLength(1)]
        public string Sexo { get; set; } = String.Empty;
	}
}

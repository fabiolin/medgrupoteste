namespace Medgrupo.API.DTOs.Contato
{
    public class ContatoResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public DateOnly DataNascimento { get; set; }
        public string Sexo { get; set; } = string.Empty;
        public int Idade { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
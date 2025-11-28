namespace Medgrupo.Domain.Extensions
{
    public static class DateOnlyExtensions
    {
        public static int CalcularIdade(this DateOnly dataNascimento)
        {
            return CalcularIdade(dataNascimento, DateOnly.FromDateTime(DateTime.Today));
        }

        public static int CalcularIdade(this DateOnly dataNascimento, DateOnly dataReferencia)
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
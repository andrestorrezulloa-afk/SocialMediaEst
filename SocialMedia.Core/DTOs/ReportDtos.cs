// SocialMedia.Core/DTOs/ReportDtos.cs
namespace SocialMedia.Core.DTOs
{
    public class UserReportDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int UsuariosDiferentes { get; set; }
    }

    public class CommentReportDto
    {
        public int IdComment { get; set; }
        public string CommentDescription { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int Edad { get; set; }
        public int CantidadComentariosMenores { get; set; }
    }

    public class PostReportDto
    {
        public int IdPost { get; set; }
        public string PostDescription { get; set; } = null!;
        public DateTime PostDate { get; set; }
    }

    public class DayCommentsDto
    {
        public string DiaSemana { get; set; } = null!;
        public int TotalComentarios { get; set; }
        public int UsuariosUnicos { get; set; }
    }

    public class MonthlyCommentsDto
    {
        public int Año { get; set; }
        public int Mes { get; set; }
        public int TotalComentarios { get; set; }
        public int MesAnterior { get; set; }
        public double CrecimientoPorcentual { get; set; }
    }
}

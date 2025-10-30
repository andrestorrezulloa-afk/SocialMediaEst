namespace SocialMedia.Infrastructure.DTOs
{
    public class CommentDto
    {
        public int IdComment { get; set; }
        public string CommentDescription { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int Edad { get; set; }
        public int CantidadComentariosMenores { get; set; }
        public string DiaSemana { get; set; } = null!;
        public int TotalComentarios { get; set; }
        public int UsuariosUnicos { get; set; }
        public int Año { get; set; }
        public int Mes { get; set; }
        public int TotalComentariosMes { get; set; }
        public int MesAnterior { get; set; }
        public double CrecimientoPorcentual { get; set; }
    }
}

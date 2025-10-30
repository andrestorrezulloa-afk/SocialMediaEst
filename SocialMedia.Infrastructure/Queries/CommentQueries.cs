namespace SocialMedia.Infrastructure.Queries
{
    public static class CommentQueries
    {
        public static string Comentarios3MesesUsuariosMayores25SqlServer = @"
            SELECT c.Id AS IdComment,
                   c.Description AS CommentDescription,
                   u.FirstName,
                   u.LastName,
                   DATEDIFF(year, u.DateOfBirth, GETDATE()) AS Edad
            FROM Comments c
            INNER JOIN Users u ON c.UserId = u.Id
            WHERE c.Date >= DATEADD(MONTH, -3, GETDATE())
              AND DATEDIFF(year, u.DateOfBirth, GETDATE()) > 25;
        ";

        public static string PostsConComentariosMenoresSqlServer = @"
            SELECT p.Id AS IdPost,
                   p.Description AS PostDescription,
                   COUNT(c.Id) AS CantidadComentariosMenores
            FROM Posts p
            INNER JOIN Comments c ON p.Id = c.PostId
            INNER JOIN Users u ON c.UserId = u.Id
            WHERE DATEDIFF(year, u.DateOfBirth, GETDATE()) < 18
            GROUP BY p.Id, p.Description;
        ";

        public static string DensidadComentariosPorDiaSqlServer = @"
            SELECT DATENAME(WEEKDAY, c.Date) AS DiaSemana,
                   COUNT(c.Id) AS TotalComentarios,
                   COUNT(DISTINCT c.UserId) AS UsuariosUnicos
            FROM Comments c
            GROUP BY DATENAME(WEEKDAY, c.Date)
            ORDER BY CASE DATENAME(WEEKDAY, c.Date)
                        WHEN 'Monday' THEN 1
                        WHEN 'Tuesday' THEN 2
                        WHEN 'Wednesday' THEN 3
                        WHEN 'Thursday' THEN 4
                        WHEN 'Friday' THEN 5
                        WHEN 'Saturday' THEN 6
                        WHEN 'Sunday' THEN 7
                     END;
        ";

        public static string CrecimientoMensualComentariosSqlServer = @"
            WITH ComentariosPorMes AS (
                SELECT YEAR(c.Date) AS Año,
                       MONTH(c.Date) AS Mes,
                       COUNT(c.Id) AS TotalComentarios
                FROM Comments c
                GROUP BY YEAR(c.Date), MONTH(c.Date)
            )
            SELECT c1.Año,
                   c1.Mes,
                   c1.TotalComentarios,
                   ISNULL(c2.TotalComentarios,0) AS MesAnterior,
                   CASE 
                       WHEN ISNULL(c2.TotalComentarios,0) = 0 THEN 100
                       ELSE ((c1.TotalComentarios - c2.TotalComentarios)*100.0)/c2.TotalComentarios
                   END AS CrecimientoPorcentual
            FROM ComentariosPorMes c1
            LEFT JOIN ComentariosPorMes c2
                   ON c1.Mes = c2.Mes + 1 AND c1.Año = c2.Año
            ORDER BY c1.Año, c1.Mes;
        ";
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace SocialMedia.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly string _connectionString;

        public ReportsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnectionSqlServer")
                ?? throw new InvalidOperationException("ConnectionSqlServer no encontrado en appsettings.json");
        }

        // DTOs locales
        public class UserSimpleDto { public string FirstName { get; set; } = null!; public string LastName { get; set; } = null!; public string Email { get; set; } = null!; }
        public class UserDistinctDto { public string FirstName { get; set; } = null!; public string LastName { get; set; } = null!; public int UsuariosDiferentes { get; set; } }
        public class CommentRecentDto { public int IdComment { get; set; } public string CommentDescription { get; set; } = null!; public string FirstName { get; set; } = null!; public string LastName { get; set; } = null!; public int Edad { get; set; } }
        public class PostSimpleDto { public int IdPost { get; set; } public string PostDescription { get; set; } = null!; public DateTime PostDate { get; set; } }
        public class PostMinorDto { public int IdPost { get; set; } public string PostDescription { get; set; } = null!; public int CantidadComentariosMenores { get; set; } }
        public class DayCommentsDto { public string DiaSemana { get; set; } = null!; public int TotalComentarios { get; set; } public int UsuariosUnicos { get; set; } }
        public class MonthlyCommentsDto { public int Año { get; set; } public int Mes { get; set; } public int TotalComentarios { get; set; } public int MesAnterior { get; set; } public double CrecimientoPorcentual { get; set; } }

        // 1) Usuarios que nunca han comentado
        [HttpGet("users/no-comments")]
        public async Task<IActionResult> GetUsersWithoutComments()
        {
            var sql = @"
                SELECT u.FirstName, u.LastName, u.Email
                FROM [Users] u
                LEFT JOIN [Comments] c ON u.Id = c.UserId
                WHERE c.Id IS NULL;
            ";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                var rows = await conn.QueryAsync<UserSimpleDto>(sql);
                return Ok(rows);
            }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        // 2) Comentarios 3 meses por >25 años
        [HttpGet("comments/recent-older25")]
        public async Task<IActionResult> GetCommentsLast3MonthsUsersOlder25()
        {
            var sql = @"
                SELECT c.Id AS IdComment,
                       c.Description AS CommentDescription,
                       u.FirstName,
                       u.LastName,
                       DATEDIFF(year, u.DateOfBirth, GETDATE()) AS Edad
                FROM [Comments] c
                INNER JOIN [Users] u ON c.UserId = u.Id
                WHERE c.Date >= DATEADD(MONTH, -3, GETDATE())
                  AND DATEDIFF(year, u.DateOfBirth, GETDATE()) > 25;
            ";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                var rows = await conn.QueryAsync<CommentRecentDto>(sql);
                return Ok(rows);
            }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        // 3) Posts sin comentarios de usuarios activos
        [HttpGet("posts/no-comments-active")]
        public async Task<IActionResult> GetPostsWithoutCommentsByActiveUsers()
        {
            var sql = @"
                SELECT p.Id AS IdPost,
                       p.Description AS PostDescription,
                       p.Date AS PostDate
                FROM [Posts] p
                LEFT JOIN [Comments] c ON p.Id = c.PostId
                LEFT JOIN [Users] u ON p.UserId = u.Id
                WHERE c.Id IS NULL
                  AND u.IsActive = 1;
            ";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                var rows = await conn.QueryAsync<PostSimpleDto>(sql);
                return Ok(rows);
            }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        // 4) Usuarios que comentaron en posts de N autores (por defecto 3)
        [HttpGet("users/comments-different-authors")]
        public async Task<IActionResult> GetUsersCommentedDifferentAuthors([FromQuery] int minAuthors = 3)
        {
            var sql = @"
                SELECT u.FirstName,
                       u.LastName,
                       COUNT(DISTINCT p.UserId) AS UsuariosDiferentes
                FROM [Comments] c
                INNER JOIN [Posts] p ON c.PostId = p.Id
                INNER JOIN [Users] u ON c.UserId = u.Id
                GROUP BY u.FirstName, u.LastName
                HAVING COUNT(DISTINCT p.UserId) >= @MinAuthors;
            ";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                var rows = await conn.QueryAsync<UserDistinctDto>(sql, new { MinAuthors = minAuthors });
                return Ok(rows);
            }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        // 5) Posts con comentarios de menores
        [HttpGet("posts/comments-by-minors")]
        public async Task<IActionResult> GetPostsWithCommentsByMinors()
        {
            var sql = @"
                SELECT p.Id AS IdPost,
                       p.Description AS PostDescription,
                       COUNT(c.Id) AS CantidadComentariosMenores
                FROM [Posts] p
                INNER JOIN [Comments] c ON p.Id = c.PostId
                INNER JOIN [Users] u ON c.UserId = u.Id
                WHERE DATEDIFF(year, u.DateOfBirth, GETDATE()) < 18
                GROUP BY p.Id, p.Description;
            ";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                var rows = await conn.QueryAsync<PostMinorDto>(sql);
                return Ok(rows);
            }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        // 6) Densidad por día
        [HttpGet("comments/density-weekday")]
        public async Task<IActionResult> GetCommentsDensityByWeekday()
        {
            var sql = @"
                SELECT DATENAME(WEEKDAY, c.Date) AS DiaSemana,
                       COUNT(c.Id) AS TotalComentarios,
                       COUNT(DISTINCT c.UserId) AS UsuariosUnicos
                FROM [Comments] c
                GROUP BY DATENAME(WEEKDAY, c.Date)
                ORDER BY MIN(DATEPART(WEEKDAY, c.Date));
            ";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                var rows = await conn.QueryAsync<DayCommentsDto>(sql);
                return Ok(rows);
            }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        // 7) Crecimiento mensual
        [HttpGet("comments/monthly-growth")]
        public async Task<IActionResult> GetMonthlyCommentsGrowth()
        {
            var sql = @"
                WITH ComentariosPorMes AS (
                    SELECT YEAR(c.Date) AS Año,
                           MONTH(c.Date) AS Mes,
                           COUNT(c.Id) AS TotalComentarios
                    FROM [Comments] c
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
                       ON (c1.Mes = c2.Mes + 1 AND c1.Año = c2.Año)
                ORDER BY c1.Año, c1.Mes;
            ";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                var rows = await conn.QueryAsync<MonthlyCommentsDto>(sql);
                return Ok(rows);
            }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }
    }
}

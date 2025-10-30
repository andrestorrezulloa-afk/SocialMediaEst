namespace SocialMedia.Infrastructure.Queries
{
    public static class UserQueries
    {
        public static string UsuariosSinComentariosSqlServer = @"
            SELECT u.FirstName, u.LastName, u.Email
            FROM Users u
            LEFT JOIN Comments c ON u.Id = c.UserId
            WHERE c.Id IS NULL;
        ";

        public static string UsuariosComentariosPostsDistintosSqlServer = @"
            SELECT u.FirstName,
                   u.LastName,
                   COUNT(DISTINCT p.UserId) AS UsuariosDiferentes
            FROM Comments c
            INNER JOIN Posts p ON c.PostId = p.Id
            INNER JOIN Users u ON c.UserId = u.Id
            GROUP BY u.FirstName, u.LastName
            HAVING COUNT(DISTINCT p.UserId) >= 3;
        ";
    }
}

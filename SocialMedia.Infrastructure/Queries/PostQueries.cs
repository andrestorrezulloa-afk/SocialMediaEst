namespace SocialMedia.Infrastructure.Queries
{
    public static class PostQueries
    {
        public static string PostQuerySqlServer = @"
            SELECT Id, UserId, Date, Description, Imagen 
            FROM Posts 
            ORDER BY Date DESC
            OFFSET 0 ROWS FETCH NEXT @Limit ROWS ONLY;
        ";

        public static string PostByUserIdQuerySqlServer = @"
            SELECT Id, UserId, Date, Description, Imagen 
            FROM Posts 
            WHERE UserId = @UserId
            ORDER BY Date DESC
            OFFSET 0 ROWS FETCH NEXT @Limit ROWS ONLY;
        ";

        public static string PostsSinComentariosUsuariosActivosSqlServer = @"
            SELECT p.Id AS IdPost,
                   p.Description AS PostDescription,
                   p.Date AS PostDate
            FROM Posts p
            LEFT JOIN Comments c ON p.Id = c.PostId
            LEFT JOIN Users u ON p.UserId = u.Id
            WHERE c.Id IS NULL
              AND u.IsActive = 1;
        ";
    }
}

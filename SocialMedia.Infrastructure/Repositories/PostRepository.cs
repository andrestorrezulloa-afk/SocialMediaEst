using Microsoft.EntityFrameworkCore;
using SocialMedia.Core.Entities;
using SocialMedia.Core.Interfaces;
using SocialMedia.Infrastructure.Data;
using SocialMedia.Infrastructure.Queries;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace SocialMedia.Infrastructure.Repositories
{
    public class PostRepository : BaseRepository<Post>, IPostRepository
    {
        private readonly IDapperContext _dapper;

        public PostRepository(SocialMediaContext context, IDapperContext dapper) : base(context)
        {
            _dapper = dapper ?? throw new ArgumentNullException(nameof(dapper));
        }

        public async Task<IEnumerable<Post>> GetAllPostByUserAsync(int idUser)
        {
            return await _entities.Where(x => x.UserId == idUser).ToListAsync();
        }

        public async Task<IEnumerable<Post>> GetAllPostDapperAsync(int limit = 10)
        {
            try
            {
                // Solo SQL Server
                string sql = PostQueries.PostQuerySqlServer;

                return await _dapper.QueryAsync<Post>(sql, new { Limit = limit });
            }
            catch (Exception err)
            {
                throw new Exception(err.Message, err);
            }
        }
    }
}

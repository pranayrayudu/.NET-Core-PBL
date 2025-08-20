using Microsoft.Data.SqlClient;
using System.Data;
using Dapper;
using UrlShortenerNotion.Models;


namespace UrlShortenerNotion.Repositories
{
    public class SqlUrlRepository : IUrlRepository
    {
        private readonly IDbConnection _dbConnection;
        public SqlUrlRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
      

        public async Task<UrlMap?> GetByShortIdAsync(string shortId)
        {
            const string sql = @"SELECT TOP (1) Id, ShortId, OriginalUrl, CreatedAt, Clicks
                             FROM dbo.UrlMap WHERE ShortId = @shortId;";
            
            return await _dbConnection.QueryFirstOrDefaultAsync<UrlMap>(sql, new { shortId });
        }

        public async Task<UrlMap> AddAsync(UrlMap urlMap)
        {
            const string sql = @"INSERT INTO dbo.UrlMap (ShortId, OriginalUrl, CreatedAt, Clicks)
                             VALUES (@ShortId, @OriginalUrl, @CreatedAt, @Clicks);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
            urlMap.Id = await _dbConnection.ExecuteScalarAsync<int>(sql, urlMap);
            return urlMap;
        }

        public async Task<IEnumerable<UrlMap>> GetAllAsync()
        {
            const string sql = @"SELECT Id, ShortId, OriginalUrl, CreatedAt, Clicks
                             FROM dbo.UrlMap ORDER BY Id DESC;";
            return await _dbConnection.QueryAsync<UrlMap>(sql);
        }

        public async Task<bool> DeleteAsync(string shortId)
        {
            const string sql = @"DELETE FROM dbo.UrlMap WHERE ShortId = @shortId;";
            return (await _dbConnection.ExecuteAsync(sql, new { shortId })) > 0;
        }

        public async Task<int> IncrementClicksAsync(string shortId)
        {
            const string sql = @"UPDATE dbo.UrlMap SET Clicks = Clicks + 1 WHERE ShortId = @shortId;";
            return await _dbConnection.ExecuteAsync(sql, new { shortId });
        }
    }
}

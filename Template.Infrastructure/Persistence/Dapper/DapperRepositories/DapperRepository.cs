using Dapper;
using Template.Application.Contracts.Persistence.Dapper;

namespace Template.Infrastructure.Persistence.Dapper.DapperRepositories
{
    public class DapperRepository(DapperContext context) : IDapperRepository
    {
        public async Task<T?> QueryFirstOrDefaultAsync<T>(
       string sql, object? param = null)
        {
            using var connection = context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<T>(sql, param);
        }

        // Multiple records
        public async Task<IEnumerable<T>> QueryAsync<T>(
            string sql, object? param = null)
        {
            using var connection = context.CreateConnection();
            return await connection.QueryAsync<T>(sql, param);
        }

        // Built-in pagination — just pass page and pageSize
        public async Task<IEnumerable<T>> QueryPagedAsync<T>(
            string sql, int page, int pageSize, object? param = null)
        {
            var offset = (page - 1) * pageSize;

            // Appends OFFSET/FETCH to whatever sql you pass in
            var pagedSql = $"{sql} OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            var parameters = new DynamicParameters(param);
            parameters.Add("Offset", offset);
            parameters.Add("PageSize", pageSize);

            using var connection = context.CreateConnection();
            return await connection.QueryAsync<T>(pagedSql, parameters);
        }

        // Fetch by Id — no need to write SELECT every time
        public async Task<T?> QuerySingleByIdAsync<T>(
            string tableName, Guid id)
        {
            var sql = $"SELECT * FROM {tableName} WHERE Id = @Id";
            using var connection = context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<T>(sql, new { Id = id });
        }

        // For INSERT / UPDATE / DELETE raw sql
        public async Task<int> ExecuteAsync(
            string sql, object? param = null)
        {
            using var connection = context.CreateConnection();
            return await connection.ExecuteAsync(sql, param);
        }

        // Exactly one record expected
        public async Task<T?> QuerySingleAsync<T>(
            string sql, object? param = null)
        {
            using var connection = context.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<T>(sql, param);
        }

        // Count queries
        public async Task<int> CountAsync(
            string sql, object? param = null)
        {
            using var connection = context.CreateConnection();
            return await connection.ExecuteScalarAsync<int>(sql, param);
        }
    }
}

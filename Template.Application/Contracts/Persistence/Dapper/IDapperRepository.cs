using System;
using System.Collections.Generic;
using System.Text;

namespace Template.Application.Contracts.Persistence.Dapper
{
    public interface IDapperRepository
    {
        Task<T?> QueryFirstOrDefaultAsync<T>(
            string sql, object? param = null);

        Task<IEnumerable<T>> QueryAsync<T>(
            string sql, object? param = null);

        Task<IEnumerable<T>> QueryPagedAsync<T>(
            string sql, int page, int pageSize, object? param = null);

        Task<T?> QuerySingleByIdAsync<T>(
            string tableName, Guid id);

        Task<int> ExecuteAsync(
            string sql, object? param = null);

        Task<T?> QuerySingleAsync<T>(
            string sql, object? param = null);

        Task<int> CountAsync(
            string sql, object? param = null);
    }
}

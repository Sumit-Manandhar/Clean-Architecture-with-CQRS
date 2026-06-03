using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Template.Infrastructure.Persistence.Dapper
{
    public class DapperContext(IConfiguration config)
{
    private readonly string _connectionString =
        config.GetConnectionString("DefaultConnection")!;

    public IDbConnection CreateConnection()
        => new SqlConnection(_connectionString);
}
}

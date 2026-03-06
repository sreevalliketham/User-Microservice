using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace eCommerce.Infrastructure.DbContext
{
    public class DapperDbContext
    {
        private readonly IConfiguration _configuration;
        private readonly IDbConnection _connection;

        public DapperDbContext(IConfiguration configuration)
        {
            _configuration = configuration;

            
            string connectionStringTemplate = _configuration.GetConnectionString("DefaultConnection")!;

            //string host = Environment.GetEnvironmentVariable("MYSQL_HOST") ?? "localhost";
            //string port = Environment.GetEnvironmentVariable("MYSQL_PORT") ?? "3306";
            //string db = Environment.GetEnvironmentVariable("MYSQL_DB") ?? "Products";
            //string user = Environment.GetEnvironmentVariable("MYSQL_USER") ?? "root";
            //string password = Environment.GetEnvironmentVariable("MYSQL_PASSWORD") ?? "";

            //string connectionString = $"Server={host};Port={port};Database={db};User Id={user};Password={password};";

            string connectionString = connectionStringTemplate
                .Replace("$SQLSERVER_HOST", Environment.GetEnvironmentVariable("SQLSERVER_HOST") ?? "localhost")
                .Replace("$SQLSERVER_PORT", Environment.GetEnvironmentVariable("SQLSERVER_PORT") ?? "localhost")
                .Replace("$SQLSERVER_DB", Environment.GetEnvironmentVariable("SQLSERVER_DB") ?? "localhost")
                .Replace("$SQLSERVER_USER", Environment.GetEnvironmentVariable("SQLSERVER_USER") ?? "localhost")
                .Replace("$SQLSERVER_PASSWORD", Environment.GetEnvironmentVariable("SQLSERVER_PASSWORD") ?? "localhost");

                        // Initialize the SQL Server connection
            _connection = new SqlConnection(connectionString);
        }

        // Expose the IDbConnection for Dapper usage
        public IDbConnection DbConnection => _connection;
    }
}

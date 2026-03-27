using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSalesOrder.Api.Data;
using MiniSalesOrder.Api.DTOs;

namespace MiniSalesOrder.Api.Services
{
    public interface IDatabaseService
    {
        Task<bool> TestConnectionAsync(SqlCredentialsDto credentials);
        Task<bool> InitializeDatabaseAsync();
        bool IsConfigured { get; }
    }

    public class DatabaseService : IDatabaseService
    {
        private readonly ICredentialService _credentialService;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DatabaseService> _logger;
        private const string DatabaseName = "MiniSalesOrderApp_Products";

        public bool IsConfigured => _credentialService.HasStoredCredentials() &&
                                     _credentialService.GetConnectionString() != null;

        public DatabaseService(
            ICredentialService credentialService,
            IServiceProvider serviceProvider,
            ILogger<DatabaseService> logger)
        {
            _credentialService = credentialService;
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task<bool> TestConnectionAsync(SqlCredentialsDto credentials)
        {
            var connStr = credentials.UseTrustedConnection
                ? $"Server={credentials.Server};Database=master;Trusted_Connection=True;TrustServerCertificate=True;"
                : $"Server={credentials.Server};Database=master;User Id={credentials.Username};Password={credentials.Password};TrustServerCertificate=True;";

            try
            {
                using var connection = new SqlConnection(connStr);
                await connection.OpenAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "SQL connection test failed");
                return false;
            }
        }

        public async Task<bool> InitializeDatabaseAsync()
        {
            var connectionString = _credentialService.GetConnectionString();
            if (connectionString == null)
                return false;

            try
            {
                // Build a connection string targeting master to check/create the database
                var masterConnStr = connectionString.Replace(
                    $"Database={DatabaseName}", "Database=master");

                using (var masterConn = new SqlConnection(masterConnStr))
                {
                    await masterConn.OpenAsync();
                    using var cmd = masterConn.CreateCommand();
                    cmd.CommandText = $@"
                        IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = @dbName)
                        BEGIN
                            CREATE DATABASE [{DatabaseName}]
                        END";
                    cmd.Parameters.AddWithValue("@dbName", DatabaseName);
                    await cmd.ExecuteNonQueryAsync();
                }

                // Now apply migrations on the actual database
                var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
                optionsBuilder.UseSqlServer(connectionString);

                using var context = new AppDbContext(optionsBuilder.Options);
                await context.Database.MigrateAsync();

                // Seed initial data
                await DatabaseSeeder.SeedAsync(context);

                _logger.LogInformation("Database initialized successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize database");
                return false;
            }
        }
    }
}

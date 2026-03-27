using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MiniSalesOrder.Api.DTOs;

namespace MiniSalesOrder.Api.Services
{
    public interface ICredentialService
    {
        bool HasStoredCredentials();
        string? GetConnectionString();
        void StoreCredentials(SqlCredentialsDto credentials);
        void ClearCredentials();
    }

    public class CredentialService : ICredentialService
    {
        private readonly string _credentialFilePath;
        private const string DatabaseName = "MiniSalesOrderApp_Products";

        public CredentialService()
        {
            var appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MiniSalesOrderApp");
            Directory.CreateDirectory(appDataPath);
            _credentialFilePath = Path.Combine(appDataPath, "credentials.dat");
        }

        public bool HasStoredCredentials()
        {
            return File.Exists(_credentialFilePath);
        }

        public string? GetConnectionString()
        {
            if (!HasStoredCredentials())
                return null;

            try
            {
                var encryptedData = File.ReadAllBytes(_credentialFilePath);
                var decryptedData = ProtectedData.Unprotect(encryptedData, null, DataProtectionScope.CurrentUser);
                var json = Encoding.UTF8.GetString(decryptedData);
                var credentials = JsonSerializer.Deserialize<SqlCredentialsDto>(json);

                if (credentials == null)
                    return null;

                return BuildConnectionString(credentials);
            }
            catch
            {
                return null;
            }
        }

        public void StoreCredentials(SqlCredentialsDto credentials)
        {
            var json = JsonSerializer.Serialize(credentials);
            var data = Encoding.UTF8.GetBytes(json);
            var encryptedData = ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser);
            File.WriteAllBytes(_credentialFilePath, encryptedData);
        }

        public void ClearCredentials()
        {
            if (File.Exists(_credentialFilePath))
                File.Delete(_credentialFilePath);
        }

        private static string BuildConnectionString(SqlCredentialsDto credentials)
        {
            if (credentials.UseTrustedConnection)
            {
                return $"Server={credentials.Server};Database={DatabaseName};Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";
            }
            return $"Server={credentials.Server};Database={DatabaseName};User Id={credentials.Username};Password={credentials.Password};TrustServerCertificate=True;MultipleActiveResultSets=true";
        }
    }
}

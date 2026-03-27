using Microsoft.AspNetCore.Mvc;
using MiniSalesOrder.Api.DTOs;
using MiniSalesOrder.Api.Services;

namespace MiniSalesOrder.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SetupController : ControllerBase
    {
        private readonly IDatabaseService _databaseService;
        private readonly ICredentialService _credentialService;

        public SetupController(IDatabaseService databaseService, ICredentialService credentialService)
        {
            _databaseService = databaseService;
            _credentialService = credentialService;
        }

        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            return Ok(new { isConfigured = _databaseService.IsConfigured });
        }

        [HttpPost("connect")]
        public async Task<IActionResult> Connect([FromBody] SqlCredentialsDto credentials)
        {
            if (string.IsNullOrWhiteSpace(credentials.Server))
                return BadRequest(new { message = "Server is required" });

            if (!credentials.UseTrustedConnection &&
                (string.IsNullOrWhiteSpace(credentials.Username) || string.IsNullOrWhiteSpace(credentials.Password)))
            {
                return BadRequest(new { message = "Username and password are required when not using trusted connection" });
            }

            var canConnect = await _databaseService.TestConnectionAsync(credentials);
            if (!canConnect)
                return BadRequest(new { message = "Unable to connect to SQL Server. Please check your credentials." });

            _credentialService.StoreCredentials(credentials);

            var initialized = await _databaseService.InitializeDatabaseAsync();
            if (!initialized)
            {
                _credentialService.ClearCredentials();
                return BadRequest(new { message = "Connected to SQL Server but failed to initialize the database." });
            }

            return Ok(new { message = "Database configured and initialized successfully" });
        }

        [HttpPost("reset")]
        public IActionResult Reset()
        {
            _credentialService.ClearCredentials();
            return Ok(new { message = "Credentials cleared. Please reconfigure." });
        }
    }
}

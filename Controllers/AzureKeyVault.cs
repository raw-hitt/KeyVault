using Azure.Security.KeyVault.Secrets;
using Microsoft.AspNetCore.Mvc;

namespace KeyVault.Controllers
{
    public class AzureKeyVault : Controller
    {
        public SecretClient _secretClient { get; set; }
        public AzureKeyVault(SecretClient secretClient)
        {
            _secretClient = secretClient;
        }

        [HttpGet("GetSecret")]
        public async Task<IActionResult> GetSecret()
        {
            try
            {
                var secret = await _secretClient.GetSecretAsync("test");
                return Ok(new { ConnectionString = secret.Value.Value });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}

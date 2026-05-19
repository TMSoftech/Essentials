using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace Essentials.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        // WARNING: Remove this controller in production!
        // This is for development/testing only

        [HttpPost("verify-password")]
        public IActionResult VerifyPassword([FromBody] PasswordTestDto request)
        {
            var saltBytes = Convert.FromBase64String(request.Salt);
            using var hmac = new HMACSHA512(saltBytes);
            var computedHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(request.Password)));

            var isMatch = computedHash == request.Hash;

            return Ok(new
            {
                isMatch = isMatch,
                providedPassword = request.Password,
                storedHash = request.Hash,
                computedHash = computedHash,
                message = isMatch ? "Password matches!" : "Password does NOT match!"
            });
        }

        [HttpPost("hash-password")]
        public IActionResult HashPassword([FromBody] string password)
        {
            using var hmac = new HMACSHA512();
            var salt = Convert.ToBase64String(hmac.Key);
            var hash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password)));

            return Ok(new
            {
                password = password,
                hash = hash,
                salt = salt,
                message = "Use these values in your database"
            });
        }
    }

    public class PasswordTestDto
    {
        public string Password { get; set; } = string.Empty;
        public string Hash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
    }
}

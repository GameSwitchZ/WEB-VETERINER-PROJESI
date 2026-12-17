

using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace VeterinerKlinikTakip.Security
{
    public class McpTokenAuthenticationHandler
        : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<IdentityUser> _userManager;

        public McpTokenAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            IConfiguration configuration,
            UserManager<IdentityUser> userManager)
            : base(options, logger, encoder)
        {
            _configuration = configuration;
            _userManager = userManager;
        }

        protected override async Task<AuthenticateResult>
            HandleAuthenticateAsync()
        {
            string authorizationHeader =
                Request.Headers["Authorization"].ToString();

            if (!authorizationHeader.StartsWith(
                "Bearer ",
                StringComparison.OrdinalIgnoreCase))
            {
                return AuthenticateResult.NoResult();
            }

            string token = authorizationHeader["Bearer ".Length..].Trim();

            string? expectedToken = _configuration["Mcp:ApiToken"];
            string? email = _configuration["Mcp:UserEmail"];

            if (string.IsNullOrWhiteSpace(expectedToken) ||
                string.IsNullOrWhiteSpace(email))
            {
                return AuthenticateResult.Fail(
                    "MCP kimlik doğrulama ayarları eksik."
                );
            }

            byte[] expectedBytes = Encoding.UTF8.GetBytes(expectedToken);
            byte[] suppliedBytes = Encoding.UTF8.GetBytes(token);

            if (expectedBytes.Length != suppliedBytes.Length ||
                !CryptographicOperations.FixedTimeEquals(
                    expectedBytes,
                    suppliedBytes))
            {
                return AuthenticateResult.Fail(
                    "Geçersiz MCP token."
                );
            }

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                return AuthenticateResult.Fail(
                    "MCP kullanıcısı bulunamadı."
                );
            }

            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.Email ?? user.UserName ?? ""),
                new Claim(ClaimTypes.Email, user.Email ?? "")
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var identity = new ClaimsIdentity(
                claims,
                Scheme.Name,
                ClaimTypes.Name,
                ClaimTypes.Role
            );

            var principal = new ClaimsPrincipal(identity);

            var ticket = new AuthenticationTicket(
                principal,
                Scheme.Name
            );

            return AuthenticateResult.Success(ticket);
        }
    }
}

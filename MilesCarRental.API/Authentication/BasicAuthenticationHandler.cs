using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace MilesCarRental.API.Authentication;

public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly IConfiguration _configuration;

    public BasicAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        IConfiguration configuration)
        : base(options, logger, encoder, clock)
    {
        _configuration = configuration;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.ContainsKey("Authorization"))
        {
            return Task.FromResult(AuthenticateResult.Fail("Authorization header missing"));
        }

        try
        {
            var authHeader = AuthenticationHeaderValue.Parse(Request.Headers["Authorization"]);

            if (!"Basic".Equals(authHeader.Scheme, StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(AuthenticateResult.Fail("Invalid authentication scheme"));
            }

            var credentials = ExtractCredentials(authHeader);

            if (credentials == null)
            {
                return Task.FromResult(AuthenticateResult.Fail("Invalid credentials format"));
            }

            var users = _configuration.GetSection("Authentication:Users").Get<List<AuthUser>>();
            var validUser = users?.FirstOrDefault(u =>
                string.Equals(u.Username, credentials.Value.username, StringComparison.Ordinal) &&
                string.Equals(u.Password, credentials.Value.password, StringComparison.Ordinal));

            if (validUser == null)
            {
                return Task.FromResult(AuthenticateResult.Fail("Invalid username or password"));
            }

            var claims = new[] { new Claim(ClaimTypes.Name, credentials.Value.username) };
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
        catch (FormatException)
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid authorization header"));
        }
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers["WWW-Authenticate"] = "Basic realm=\"MilesCarRental API\"";
        return base.HandleChallengeAsync(properties);
    }

    private static (string username, string password)? ExtractCredentials(AuthenticationHeaderValue authHeader)
    {
        if (string.IsNullOrWhiteSpace(authHeader.Parameter))
        {
            return null;
        }

        var credentialBytes = Convert.FromBase64String(authHeader.Parameter);
        var decoded = Encoding.UTF8.GetString(credentialBytes);
        var parts = decoded.Split(':', 2);

        if (parts.Length != 2)
        {
            return null;
        }

        return (parts[0], parts[1]);
    }
}

public class AuthUser
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

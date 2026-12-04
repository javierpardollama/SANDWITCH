using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Sandwitch.Application.Options.Authentication;
using Sandwitch.Application.Profiles;
using Sandwitch.Domain.Managers;

namespace Sandwitch.Application.Handlers.Authentication;

/// <summary>
/// Represents a <see cref="BasicAuthenticationHandler" /> class. Inherits <see cref="AuthenticationHandler{AuthenticationSchemeOptions}" />
/// </summary>
/// <param name="options">Injected <see cref="IOptionsMonitor{AuthenticationSchemeOptions}" /></param>
/// <param name="logger">Injected <see cref="ILoggerFactory" /></param>
/// <param name="encoder">Injected <see cref="UrlEncoder" /></param>
/// <param name="credentialManager">Injected <see cref="ICredentialManager" /></param>
public class BasicAuthenticationHandler(
    IOptionsMonitor<BasicAuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    ICredentialManager credentialManager) : AuthenticationHandler<BasicAuthenticationSchemeOptions>(options, logger, encoder)
{
    /// <summary>
    /// Creates Authentication Ticket
    /// </summary>
    /// <param name="credentials">Injected <see cref="Tuple{string, string, string}" /></param>
    /// <returns>Instance of <see cref="AuthenticationTicket" /></returns>
    private AuthenticationTicket CreateTicket((string Name, string Password, string Scheme) @credentials)
    {
        List<Claim> @claims =
        [
            new(ClaimTypes.Name, @credentials.Name),
            new(ClaimTypes.AuthenticationInstant, new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds().ToString()),
            new(ClaimTypes.Locality, CultureInfo.CurrentCulture.TwoLetterISOLanguageName),
            new(ClaimTypes.Version, Environment.OSVersion.VersionString),
            new(ClaimTypes.System, Environment.MachineName)
        ];

        return new AuthenticationTicket(
            new ClaimsPrincipal(new ClaimsIdentity(@claims,
                Scheme.Name)),
            Scheme.Name);
    }

    /// <summary>
    /// Handles Authentication Asynchronously
    /// </summary>
    /// <returns>Instance of <see cref="AuthenticateResult" /></returns>
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        (string Name, string Password, string Scheme) @credentials;

        try
        {
            @credentials = Request.ToTuple();
        }
        catch (Exception @exception)
        {
            return Task.FromResult(AuthenticateResult.Fail(@exception));
        }

        return credentialManager.CanAuthenticate(@credentials.Name, @credentials.Password, @credentials.Scheme)
            ? Task.FromResult(AuthenticateResult.Success(CreateTicket(@credentials)))
            : Task.FromResult(AuthenticateResult.Fail("Invalid username or password."));
    }

}

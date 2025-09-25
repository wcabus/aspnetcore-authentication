using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using AuthenticationProperties = AspNetCore.AuthExplained.Authentication.Core.AuthenticationProperties;

namespace AspNetCore.AuthExplained.Authentication.OpenIdConnect.Events;

/// <summary>
/// A context for <see cref="OpenIdConnectEvents.AuthenticationFailed"/>.
/// </summary>
public class AuthenticationFailedContext : Core.Events.RemoteAuthenticationContext<OpenIdConnectOptions>
{
    /// <summary>
    /// Initializes a new instance of <see cref="AuthenticationFailedContext"/>.
    /// </summary>
    /// <inheritdoc />
    public AuthenticationFailedContext(HttpContext context, AuthenticationScheme scheme, OpenIdConnectOptions options)
        : base(context, scheme, options, new AuthenticationProperties())
    { }

    /// <summary>
    /// Gets or sets the <see cref="OpenIdConnectMessage"/>.
    /// </summary>
    public OpenIdConnectMessage ProtocolMessage { get; set; } = default!;

    /// <summary>
    /// Gets or sets the exception associated with the failure.
    /// </summary>
    public Exception Exception { get; set; } = default!;
}
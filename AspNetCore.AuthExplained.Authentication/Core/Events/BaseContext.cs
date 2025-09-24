using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;

namespace AspNetCore.AuthExplained.Authentication.Core.Events;

/// <summary>
/// Base class used by other context classes.
/// </summary>
public abstract class BaseContext<TOptions> where TOptions : AuthenticationSchemeOptions
{
    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="scheme">The authentication scheme.</param>
    /// <param name="options">The authentication options associated with the scheme.</param>
    protected BaseContext(HttpContext context, AuthenticationScheme scheme, TOptions options)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(scheme);
        ArgumentNullException.ThrowIfNull(options);

        HttpContext = context;
        Scheme = scheme;
        Options = options;
    }

    /// <summary>
    /// The authentication scheme.
    /// </summary>
    public AuthenticationScheme Scheme { get; }

    /// <summary>
    /// Gets the authentication options associated with the scheme.
    /// </summary>
    public TOptions Options { get; }

    /// <summary>
    /// The context.
    /// </summary>
    public HttpContext HttpContext { get; }

    /// <summary>
    /// The request.
    /// </summary>
    public HttpRequest Request => HttpContext.Request;

    /// <summary>
    /// The response.
    /// </summary>
    public HttpResponse Response => HttpContext.Response;
}
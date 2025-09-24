using Microsoft.AspNetCore.Http;

namespace AspNetCore.AuthExplained.Authentication.Core;

public interface IAuthenticationHandlerProvider
{
    /// <summary>
    /// Returns the handler instance that will be used.
    /// </summary>
    /// <param name="context">The <see cref="HttpContext"/>.</param>
    /// <param name="authenticationScheme">The name of the authentication scheme being handled.</param>
    /// <returns>The handler instance.</returns>
    Task<IAuthenticationHandler?> GetHandlerAsync(HttpContext context, string authenticationScheme);
}
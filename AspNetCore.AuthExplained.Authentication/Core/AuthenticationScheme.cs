using System.Diagnostics.CodeAnalysis;

namespace AspNetCore.AuthExplained.Authentication.Core;

public class AuthenticationScheme
{
    public AuthenticationScheme(string name, string? displayName, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] Type handlerType)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(handlerType);
        if (!typeof(IAuthenticationHandler).IsAssignableFrom(handlerType))
        {
            throw new ArgumentException("handlerType must implement IAuthenticationHandler.");
        }

        Name = name;
        HandlerType = handlerType;
        DisplayName = displayName;
    }

    /// <summary>
    /// The name of the authentication scheme.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// The display name for the scheme. Null is valid and used for non user facing schemes.
    /// </summary>
    public string? DisplayName { get; }

    /// <summary>
    /// The <see cref="IAuthenticationHandler"/> type that handles this scheme.
    /// </summary>
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
    public Type HandlerType { get; }
}
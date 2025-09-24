using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;

namespace AspNetCore.AuthExplained.Authentication.Core;

/// <summary>
/// Contains the result of an Authenticate call
/// </summary>
public class AuthenticateResult : Microsoft.AspNetCore.Authentication.AuthenticateResult
{
    private static readonly AuthenticateResult _noResult = new() { None = true };

    /// <summary>
    /// Creates a new <see cref="AuthenticateResult"/> instance.
    /// </summary>
    protected AuthenticateResult() { }

    /// <summary>
    /// If a ticket was produced, authenticate was successful.
    /// </summary>
    [MemberNotNullWhen(true, nameof(Ticket), nameof(Principal), nameof(Properties))]
    public new bool Succeeded => Ticket != null;

    private AuthenticationTicket? _ticket;
    private AuthenticationProperties? _properties;
    
    /// <summary>
    /// The authentication ticket.
    /// </summary>
    public new AuthenticationTicket? Ticket
    {
        get => _ticket;
        protected set
        {
            _ticket = value;
            base.Ticket = value is null ? null : new Microsoft.AspNetCore.Authentication.AuthenticationTicket(
                value.Principal,
                (Microsoft.AspNetCore.Authentication.AuthenticationProperties?)value.Properties, 
                value.AuthenticationScheme);
        }
    }

    /// <summary>
    /// Gets the claims-principal with authenticated user identities.
    /// </summary>
    public new ClaimsPrincipal? Principal => Ticket?.Principal;

    /// <summary>
    /// Additional state values for the authentication session.
    /// </summary>
    public new AuthenticationProperties? Properties
    {
        get => _properties;
        protected set
        {
            _properties = value;
            base.Properties = value is null ? null : new Microsoft.AspNetCore.Authentication.AuthenticationProperties(value.Items, value.Parameters);
        }
    }

    /// <summary>
    /// Holds failure information from the authentication.
    /// </summary>
    public new Exception? Failure
    {
        get => base.Failure;
        protected set => base.Failure = value;
    }

    /// <summary>
    /// Indicates that there was no information returned for this authentication scheme.
    /// </summary>
    public new bool None
    {
        get => base.None; 
        protected set => base.None = value;
    }

    /// <summary>
    /// Create a new deep copy of the result
    /// </summary>
    /// <returns>A copy of the result</returns>
    public new AuthenticateResult Clone()
    {
        if (None)
        {
            return NoResult();
        }
        if (Failure != null)
        {
            return Fail(Failure, Properties?.Clone());
        }
        if (Succeeded)
        {
            return Success(Ticket!.Clone());
        }
        // This shouldn't happen
        throw new NotImplementedException();
    }
    
    public static AuthenticateResult? FromBase(Microsoft.AspNetCore.Authentication.AuthenticateResult? result)
    {
        if (result is null)
        {
            return null;
        }
        
        if (result.None)
        {
            return NoResult();
        }
        if (result.Failure != null)
        {
            return Fail(result.Failure, result.Properties is null ? null : new AuthenticationProperties(result.Properties.Items, result.Properties.Parameters));
        }
        if (result.Succeeded)
        {
            var ticket = result.Ticket is null
                ? null
                : new AuthenticationTicket(
                    result.Ticket.Principal,
                    new AuthenticationProperties(result.Ticket.Properties.Items, result.Ticket.Properties.Parameters),
                    result.Ticket.AuthenticationScheme);
            return Success(ticket!);
        }
        throw new NotImplementedException();
    }

    /// <summary>
    /// Indicates that authentication was successful.
    /// </summary>
    /// <param name="ticket">The ticket representing the authentication result.</param>
    /// <returns>The result.</returns>
    public static AuthenticateResult Success(AuthenticationTicket ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        return new AuthenticateResult() { Ticket = ticket, Properties = ticket.Properties };
    }

    /// <summary>
    /// Indicates that there was no information returned for this authentication scheme.
    /// </summary>
    /// <returns>The result.</returns>
    public new static AuthenticateResult NoResult()
    {
        return _noResult;
    }

    /// <summary>
    /// Indicates that there was a failure during authentication.
    /// </summary>
    /// <param name="failure">The failure exception.</param>
    /// <returns>The result.</returns>
    public new static AuthenticateResult Fail(Exception failure)
    {
        return new AuthenticateResult() { Failure = failure };
    }

    /// <summary>
    /// Indicates that there was a failure during authentication.
    /// </summary>
    /// <param name="failure">The failure exception.</param>
    /// <param name="properties">Additional state values for the authentication session.</param>
    /// <returns>The result.</returns>
    public static AuthenticateResult Fail(Exception failure, AuthenticationProperties? properties)
    {
        return new AuthenticateResult() { Failure = failure, Properties = properties };
    }

    /// <summary>
    /// Indicates that there was a failure during authentication.
    /// </summary>
    /// <param name="failureMessage">The failure message.</param>
    /// <returns>The result.</returns>
    public new static AuthenticateResult Fail(string failureMessage)
        => Fail(new AuthenticationFailureException(failureMessage));

    /// <summary>
    /// Indicates that there was a failure during authentication.
    /// </summary>
    /// <param name="failureMessage">The failure message.</param>
    /// <param name="properties">Additional state values for the authentication session.</param>
    /// <returns>The result.</returns>
    public static AuthenticateResult Fail(string failureMessage, AuthenticationProperties? properties)
        => Fail(new AuthenticationFailureException(failureMessage), properties);
}
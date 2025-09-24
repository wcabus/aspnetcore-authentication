using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.Features.Authentication;

namespace AspNetCore.AuthExplained.Authentication.Core;

/// <summary>
/// Keeps the User and AuthenticationResult consistent with each other
/// </summary>
internal class AuthenticationFeatures : IAuthenticateResultFeature, IHttpAuthenticationFeature
{
    private ClaimsPrincipal? _user;
    private AuthenticateResult? _result;

    public AuthenticationFeatures(AuthenticateResult result)
    {
        AuthenticateResult = result;
    }
    
    public AuthenticateResult? AuthenticateResult
    {
        get => _result;
        set
        {
            _result = value;
            _user = _result?.Principal;
        }
    }
    
    Microsoft.AspNetCore.Authentication.AuthenticateResult? IAuthenticateResultFeature.AuthenticateResult
    {
        get => AuthenticateResult;
        set => AuthenticateResult = AuthenticateResult.FromBase(value);
    }

    public ClaimsPrincipal? User
    {
        get => _user;
        set
        {
            _user = value;
            _result = null;
        }
    }
}
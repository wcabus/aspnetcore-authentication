namespace AspNetCore.AuthExplained.Authentication.Core;

/// <summary>
/// Name/Value representing a token.
/// </summary>
public class AuthenticationToken
{
    /// <summary>
    /// Name.
    /// </summary>
    public string Name { get; set; } = default!;

    /// <summary>
    /// Value.
    /// </summary>
    public string Value { get; set; } = default!;
}
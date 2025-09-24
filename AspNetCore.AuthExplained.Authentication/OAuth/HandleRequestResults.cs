using AspNetCore.AuthExplained.Authentication.Core;

namespace AspNetCore.AuthExplained.Authentication.OAuth;

internal static class HandleRequestResults
{
    internal static HandleRequestResult InvalidState = HandleRequestResult.Fail("The oauth state was missing or invalid.");
}
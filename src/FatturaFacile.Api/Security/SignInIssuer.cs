// <copyright file="SignInIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Siem;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Siem;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Security;

/// <summary>
/// Opens an authenticated session for an account whose identity was already proven by another channel (second
/// factor challenge, passkey, single sign-on). It does what the Identity "/login" endpoint does after the password
/// check: it signs the principal in with the cookie scheme (SPA) or the bearer scheme (the access and refresh tokens
/// are written to the response body by the bearer handler).
/// </summary>
/// <param name="signInManager">The Identity sign-in manager.</param>
/// <param name="auditor">The access audit log.</param>
public sealed class SignInIssuer(SignInManager<ApplicationUser> signInManager, AuthenticationAuditor auditor)
{
    /// <summary>
    /// Signs the account in.
    /// </summary>
    /// <param name="user">The verified account.</param>
    /// <param name="useCookies">Whether to issue the session cookie instead of bearer tokens.</param>
    /// <param name="authenticationMethod">The method recorded in the authentication claims ("passkey", "sso_oidc", "mfa", ...).</param>
    /// <returns>An empty result for bearer sign-ins (the body is written by the handler) or a 200 envelope for cookies.</returns>
    public Task<IActionResult> IssueAsync(ApplicationUser user, bool useCookies, string authenticationMethod)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentException.ThrowIfNullOrWhiteSpace(authenticationMethod);
        return IssueCoreAsync(user, useCookies, authenticationMethod);
    }

    private async Task<IActionResult> IssueCoreAsync(ApplicationUser user, bool useCookies, string authenticationMethod)
    {
        signInManager.AuthenticationScheme = useCookies ? IdentityConstants.ApplicationScheme : IdentityConstants.BearerScheme;
        await signInManager.SignInAsync(user, isPersistent: false, authenticationMethod).ConfigureAwait(false);
        await auditor.RecordAsync(AccessEventTypes.LoginSuccess, (user.Id, null), authenticationMethod, CancellationToken.None).ConfigureAwait(false);
        return useCookies
            ? new OkObjectResult(ApiResponse.Success<object>(new { authenticated = true }))
            : new EmptyResult();
    }
}

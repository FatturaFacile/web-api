// <copyright file="MobileBearerTokenIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Claims;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Mobile;

/// <summary>
/// <see cref="IMobileTokenIssuer"/> over the bearer token handler of ASP.NET Core Identity: the tokens it protects are the ones the
/// "/login" endpoint writes to its response, and the principal comes from the same claims factory, which opens the server-side
/// session.
/// </summary>
/// <param name="signIn">The sign-in manager.</param>
/// <param name="users">The user manager.</param>
/// <param name="bearer">The options of the bearer scheme.</param>
/// <param name="clock">The clock.</param>
public sealed class MobileBearerTokenIssuer(
    SignInManager<ApplicationUser> signIn,
    UserManager<ApplicationUser> users,
    IOptionsMonitor<BearerTokenOptions> bearer,
    IDateTimeProvider clock) : IMobileTokenIssuer
{
    /// <inheritdoc/>
    public Task<MobileAccessToken?> IssueAsync(Guid userId, CancellationToken cancellationToken) => IssueCoreAsync(userId);

    private async Task<MobileAccessToken?> IssueCoreAsync(Guid userId)
    {
        var user = await users.FindByIdAsync(userId.ToString("D", CultureInfo.InvariantCulture)).ConfigureAwait(false);
        if (user is null)
        {
            return null;
        }

        var principal = await signIn.CreateUserPrincipalAsync(user).ConfigureAwait(false);
        var options = bearer.Get(IdentityConstants.BearerScheme);
        var now = new DateTimeOffset(DateTime.SpecifyKind(clock.UtcNow, DateTimeKind.Utc));
        var accessExpires = now + options.BearerTokenExpiration;
        var access = options.BearerTokenProtector.Protect(new AuthenticationTicket(principal, new AuthenticationProperties { ExpiresUtc = accessExpires }, IdentityConstants.BearerScheme));
        var refresh = options.RefreshTokenProtector.Protect(new AuthenticationTicket(principal, new AuthenticationProperties { ExpiresUtc = now + options.RefreshTokenExpiration }, IdentityConstants.BearerScheme));
        Guid? sessionId = Guid.TryParse(principal.FindFirstValue(FatturaFacileClaimTypes.SessionId), CultureInfo.InvariantCulture, out var id) ? id : null;
        return new MobileAccessToken(access, refresh, accessExpires.UtcDateTime, sessionId);
    }
}

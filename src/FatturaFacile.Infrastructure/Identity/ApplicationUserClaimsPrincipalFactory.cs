// <copyright file="ApplicationUserClaimsPrincipalFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Claims;
using FatturaFacile.Application.Iam.Sessions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Identity;

/// <summary>
/// Adds the FatturaFacile claims (platform administrator, active flag, locale, display name) to the principal of a
/// user, so cookie and bearer authentication carry them without a database lookup per request.
/// </summary>
/// <param name="userManager">The user manager.</param>
/// <param name="optionsAccessor">The identity options.</param>
/// <param name="sessions">The session registry: every issued identity belongs to a server-side session.</param>
public sealed class ApplicationUserClaimsPrincipalFactory(UserManager<ApplicationUser> userManager, IOptions<IdentityOptions> optionsAccessor, IUserSessionRegistry sessions)
    : UserClaimsPrincipalFactory<ApplicationUser>(userManager, optionsAccessor)
{
    /// <inheritdoc/>
    protected override Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return GenerateClaimsCoreAsync(user);
    }

    private async Task<ClaimsIdentity> GenerateClaimsCoreAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user).ConfigureAwait(false);
        identity.AddClaim(new Claim(FatturaFacileClaimTypes.IsPlatformAdmin, user.IsPlatformAdmin ? "true" : "false"));
        identity.AddClaim(new Claim(FatturaFacileClaimTypes.IsActive, user.IsActive ? "true" : "false"));
        identity.AddClaim(new Claim(FatturaFacileClaimTypes.Locale, user.Locale));
        identity.AddClaim(new Claim(FatturaFacileClaimTypes.DisplayName, user.Name));
        var sessionId = await sessions.OpenAsync(user.Id, user.ActiveTenantId, CancellationToken.None).ConfigureAwait(false);
        identity.AddClaim(new Claim(FatturaFacileClaimTypes.SessionId, sessionId.ToString("D", CultureInfo.InvariantCulture)));
        return identity;
    }
}

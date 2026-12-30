// <copyright file="ImpersonationTokenIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Claims;
using FatturaFacile.Application.Iam.Impersonation;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Security;

/// <summary>
/// Protects an access token of the Identity bearer scheme for an impersonation. The claims factory is deliberately not
/// used: it would reuse the sessions of the impersonated member. Platform and Identity roles are never carried.
/// </summary>
/// <param name="users">The user manager.</param>
/// <param name="bearer">The options of the bearer scheme.</param>
/// <param name="identity">The identity options.</param>
public sealed class ImpersonationTokenIssuer(
    UserManager<ApplicationUser> users,
    IOptionsMonitor<BearerTokenOptions> bearer,
    IOptions<IdentityOptions> identity) : IImpersonationTokenIssuer
{
    /// <inheritdoc/>
    public Task<string> IssueAsync(ImpersonationTicket ticket, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        return IssueCoreAsync(ticket);
    }

    private async Task<string> IssueCoreAsync(ImpersonationTicket ticket)
    {
        var user = await users.FindByIdAsync(ticket.UserId.ToString("D", CultureInfo.InvariantCulture)).ConfigureAwait(false)
            ?? throw new InvalidOperationException("The impersonated account does not exist.");
        var types = identity.Value.ClaimsIdentity;
        var claims = new ClaimsIdentity(IdentityConstants.BearerScheme, types.UserNameClaimType, types.RoleClaimType);
        claims.AddClaims(
        [
            new Claim(types.UserIdClaimType, ticket.UserId.ToString("D", CultureInfo.InvariantCulture)),
            new Claim(types.UserNameClaimType, user.UserName ?? string.Empty),
            new Claim(types.EmailClaimType, user.Email ?? string.Empty),
            new Claim(types.SecurityStampClaimType, user.SecurityStamp ?? string.Empty),
            new Claim(FatturaFacileClaimTypes.IsPlatformAdmin, "false"),
            new Claim(FatturaFacileClaimTypes.IsActive, "true"),
            new Claim(FatturaFacileClaimTypes.Locale, user.Locale),
            new Claim(FatturaFacileClaimTypes.DisplayName, user.Name),
            new Claim(FatturaFacileClaimTypes.SessionId, ticket.SessionId.ToString("D", CultureInfo.InvariantCulture)),
            new Claim(FatturaFacileClaimTypes.Impersonator, ticket.ActorId.ToString("D", CultureInfo.InvariantCulture)),
            new Claim(FatturaFacileClaimTypes.ImpersonationTenant, ticket.TenantId.ToString("D", CultureInfo.InvariantCulture)),
            new Claim(FatturaFacileClaimTypes.ImpersonationExpiry, ticket.ExpiresAt.Ticks.ToString(CultureInfo.InvariantCulture)),
        ]);
        var properties = new AuthenticationProperties { ExpiresUtc = new DateTimeOffset(DateTime.SpecifyKind(ticket.ExpiresAt, DateTimeKind.Utc)) };
        return bearer.Get(IdentityConstants.BearerScheme).BearerTokenProtector
            .Protect(new AuthenticationTicket(new ClaimsPrincipal(claims), properties, IdentityConstants.BearerScheme));
    }
}

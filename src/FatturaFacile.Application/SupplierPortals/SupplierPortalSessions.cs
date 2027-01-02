// <copyright file="SupplierPortalSessions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Issues and checks the bearer sessions of suppliers, on the shared portal token table.</summary>
/// <param name="portalTokens">The shared token service.</param>
/// <param name="tokens">The tokens.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="users">The portal users.</param>
/// <param name="onboardings">The onboardings.</param>
/// <param name="clock">The clock.</param>
public sealed class SupplierPortalSessions(
    PortalTokenService portalTokens,
    IRepository<PortalAccessToken> tokens,
    IRepository<Supplier> suppliers,
    IRepository<SupplierPortalUser> users,
    IRepository<SupplierPortalOnboarding> onboardings,
    TimeProvider clock)
{
    /// <summary>The session lifetime in hours.</summary>
    public const int SessionHours = 8;

    /// <summary>Describes a session.</summary>
    /// <param name="plaintext">The token, when just issued.</param>
    /// <param name="identity">The identity.</param>
    /// <returns>The view.</returns>
    public static SupplierPortalSessionDto ToDto(string? plaintext, SupplierPortalIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(identity);
        var user = identity.User;
        return new SupplierPortalSessionDto(plaintext, identity.Token.ExpiresAt, identity.Supplier.Id, identity.Supplier.CompanyName, user?.Id, user?.Name, user?.OrgRole ?? SupplierPortalVocabulary.GuestRole)
        {
            TenantId = identity.Supplier.TenantId,
            User = user is null
                ? null
                : PortalUserMapping.ToDto(user),
        };
    }

    /// <summary>Ends the sessions and pending sign-ins of a portal user; the caller saves.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="exceptTokenId">A session that stays.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RevokeAsync(Guid userId, Guid? exceptTokenId, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var open = await tokens.ListAsync(t => t.ScopeId == userId && t.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        foreach (var token in open.Where(t => t.Id != exceptTokenId))
        {
            token.Revoke(now);
            tokens.Update(token);
        }
    }

    /// <summary>Adds a session for a supplier of the current tenant; the caller saves it.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="user">The portal user, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session with its token.</returns>
    public Task<SupplierPortalSessionDto> OpenAsync(Supplier supplier, SupplierPortalUser? user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return OpenCoreAsync(supplier, user, cancellationToken);
    }

    /// <summary>Resolves a bearer token, which also selects its tenant.</summary>
    /// <param name="bearer">The token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identity.</returns>
    /// <exception cref="UnauthenticatedException">No usable supplier session.</exception>
    public async Task<SupplierPortalIdentity> ResolveAsync(string? bearer, CancellationToken cancellationToken)
    {
        PortalAccessToken token;
        try
        {
            token = await portalTokens.ResolveTokenAsync(bearer, SupplierPortalVocabulary.SessionTokenType, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is EntityNotFoundException or GoneException)
        {
            throw SupplierPortalErrors.SessionRequired();
        }

        var isUser = string.Equals(token.ScopeType, SupplierPortalVocabulary.UserScope, StringComparison.Ordinal);
        if (token.ScopeId is not { } scopeId || (!isUser && !string.Equals(token.ScopeType, SupplierPortalVocabulary.SupplierScope, StringComparison.Ordinal)))
        {
            throw SupplierPortalErrors.SessionRequired();
        }

        SupplierPortalUser? user = null;
        if (isUser)
        {
            user = await users.GetByIdAsync(scopeId, cancellationToken).ConfigureAwait(false);
            if (user is null || string.Equals(user.Status, SupplierPortalVocabulary.UserSuspended, StringComparison.Ordinal))
            {
                throw SupplierPortalErrors.SessionRequired();
            }
        }

        var supplier = await suppliers.GetByIdAsync(user?.SupplierId ?? scopeId, cancellationToken).ConfigureAwait(false);
        return supplier is null || await IsBlockedAsync(supplier.Id, cancellationToken).ConfigureAwait(false)
            ? throw SupplierPortalErrors.SessionRequired()
            : new SupplierPortalIdentity(supplier, user, token);
    }

    private async Task<SupplierPortalSessionDto> OpenCoreAsync(Supplier supplier, SupplierPortalUser? user, CancellationToken cancellationToken)
    {
        if (string.Equals(user?.Status, SupplierPortalVocabulary.UserSuspended, StringComparison.Ordinal) || await IsBlockedAsync(supplier.Id, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.SessionRequired();
        }

        var plaintext = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
        var expiresAt = clock.GetUtcNow().UtcDateTime.AddHours(SessionHours);
        var token = new PortalAccessToken(supplier.ContactId ?? supplier.Id, PortalTokenService.HashToken(plaintext), SupplierPortalVocabulary.SessionTokenType, expiresAt, isSingleUse: false);
        token.AssignTenant(supplier.TenantId);
        token.LimitTo(user is null ? SupplierPortalVocabulary.SupplierScope : SupplierPortalVocabulary.UserScope, user?.Id ?? supplier.Id);
        await tokens.AddAsync(token, cancellationToken).ConfigureAwait(false);
        return ToDto(plaintext, new SupplierPortalIdentity(supplier, user, token));
    }

    private Task<bool> IsBlockedAsync(Guid supplierId, CancellationToken cancellationToken) =>
        onboardings.AnyAsync(o => o.SupplierId == supplierId && o.Status == SupplierPortalVocabulary.Blocked, cancellationToken);
}

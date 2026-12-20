// <copyright file="PortalTokenService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Issues, resolves, validates, and audits customer portal magic-link and session tokens.
/// </summary>
/// <param name="crossTenantTokens">Cross-tenant reader for portal access tokens.</param>
/// <param name="tokens">Tenant-scoped repository for portal access tokens.</param>
/// <param name="activityLogs">Tenant-scoped repository for portal activity logs.</param>
/// <param name="companies">Tenant repository.</param>
/// <param name="tenants">Tenant context provider.</param>
/// <param name="timeProvider">Time provider.</param>
/// <param name="unitOfWork">Unit of work.</param>
public sealed class PortalTokenService(
    ICrossTenantReader<PortalAccessToken> crossTenantTokens,
    IRepository<PortalAccessToken> tokens,
    IRepository<PortalActivityLog> activityLogs,
    IRepository<Tenant> companies,
    ITenantProvider tenants,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
{
    /// <summary>Computes the lowercase SHA-256 hex digest of a plaintext token.</summary>
    /// <param name="plaintext">The plaintext token.</param>
    /// <returns>The lowercase SHA-256 hex string.</returns>
    public static string HashToken(string plaintext) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(plaintext)));

    /// <summary>
    /// Creates and persists a new portal token, returning both the plaintext 64-char hex secret and the persisted entity.
    /// </summary>
    /// <param name="contact">The customer contact.</param>
    /// <param name="tokenType">The token type.</param>
    /// <param name="expiresAt">The expiration timestamp.</param>
    /// <param name="isSingleUse">Whether the token is single-use.</param>
    /// <param name="scopeType">Optional scope type.</param>
    /// <param name="scopeId">Optional scope record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plaintext token and persisted entity.</returns>
    public Task<(string Plaintext, PortalAccessToken Model)> CreateTokenAsync(
        Contact contact,
        string tokenType,
        DateTime expiresAt,
        bool isSingleUse = false,
        string? scopeType = null,
        Guid? scopeId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(contact);
        return CreateTokenCoreAsync(contact, tokenType, expiresAt, isSingleUse, scopeType, scopeId, cancellationToken);
    }

    /// <summary>
    /// Resolves and validates a plaintext portal token, binding the active tenant context.
    /// </summary>
    /// <param name="plaintext">The plaintext token.</param>
    /// <param name="requiredType">Optional required token type; when null, any customer portal token type is accepted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolved and touched <see cref="PortalAccessToken"/>.</returns>
    public async Task<PortalAccessToken> ResolveTokenAsync(
        string? plaintext,
        string? requiredType = null,
        CancellationToken cancellationToken = default)
    {
        var isSession = string.Equals(requiredType, PortalAccessToken.SessionTokenType, StringComparison.Ordinal);
        var trimmed = plaintext?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            throw isSession ? PortalErrors.SessionRequired() : PortalErrors.LinkNotFound();
        }

        var hash = HashToken(trimmed);
        var found = await crossTenantTokens.ListAsync(t => t.TokenHash == hash, cancellationToken).ConfigureAwait(false);
        var candidate = found.Count > 0 ? found[0] : null;

        var isAccepted = candidate?.TenantId is not null
            && (requiredType is not null
                ? string.Equals(candidate.TokenType, requiredType, StringComparison.Ordinal)
                : candidate.OpensCustomerPortal);

        if (!isAccepted || candidate!.TenantId is not { } tenantId)
        {
            throw isSession ? PortalErrors.SessionRequired() : PortalErrors.LinkNotFound();
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        if (!candidate.IsValid(now))
        {
            throw isSession ? PortalErrors.SessionRequired() : PortalErrors.LinkExpired();
        }

        _ = await companies.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw (isSession ? PortalErrors.SessionRequired() : PortalErrors.LinkNotFound());

        tenants.SetTenant(tenantId);

        var tracked = await tokens.GetByIdAsync(candidate.Id, cancellationToken).ConfigureAwait(false);
        if (tracked?.IsValid(now) != true)
        {
            throw isSession ? PortalErrors.SessionRequired() : PortalErrors.LinkExpired();
        }

        tracked.Touch(now);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return tracked;
    }

    /// <summary>
    /// Records an audit log entry for a customer portal action.
    /// </summary>
    /// <param name="token">The portal access token.</param>
    /// <param name="action">The action name.</param>
    /// <param name="subjectType">Optional subject type.</param>
    /// <param name="subjectId">Optional subject identifier.</param>
    /// <param name="client">Optional client IP and user-agent metadata.</param>
    /// <param name="metadata">Optional metadata dictionary.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created activity log entry.</returns>
    public Task<PortalActivityLog> LogActivityAsync(
        PortalAccessToken token,
        string action,
        string? subjectType = null,
        Guid? subjectId = null,
        PortalClientInfo? client = null,
        IReadOnlyDictionary<string, object?>? metadata = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(token);
        return LogActivityCoreAsync(token, action, subjectType, subjectId, client, metadata, cancellationToken);
    }

    private async Task<(string Plaintext, PortalAccessToken Model)> CreateTokenCoreAsync(
        Contact contact,
        string tokenType,
        DateTime expiresAt,
        bool isSingleUse,
        string? scopeType,
        Guid? scopeId,
        CancellationToken cancellationToken)
    {
        var plaintext = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
        var hash = HashToken(plaintext);

        var model = new PortalAccessToken(contact.Id, hash, tokenType, expiresAt, isSingleUse);
        model.AssignTenant(contact.TenantId);
        if (scopeType is not null && scopeId is { } sid)
        {
            model.LimitTo(scopeType, sid);
        }

        await tokens.AddAsync(model, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return (plaintext, model);
    }

    private async Task<PortalActivityLog> LogActivityCoreAsync(
        PortalAccessToken token,
        string action,
        string? subjectType,
        Guid? subjectId,
        PortalClientInfo? client,
        IReadOnlyDictionary<string, object?>? metadata,
        CancellationToken cancellationToken)
    {
        var log = new PortalActivityLog(
            token.ContactId,
            token.Id,
            action,
            string.IsNullOrWhiteSpace(client?.IpAddress) ? "127.0.0.1" : client.IpAddress);
        log.AssignTenant(token.TenantId);

        var metadataJson = metadata is { Count: > 0 } ? JsonSerializer.Serialize(metadata) : null;
        log.WithDetails(subjectType, subjectId, client?.UserAgent, metadataJson);

        await activityLogs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return log;
    }
}

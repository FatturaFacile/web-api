// <copyright file="ScimToken.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// The bearer token an identity provider uses to call the SCIM provisioning API of a tenant (table "scim_tokens").
/// Only the hash and a short hint of the token are stored.
/// </summary>
public sealed class ScimToken : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ScimToken"/> class.
    /// </summary>
    /// <param name="tokenHash">The hash of the token.</param>
    /// <param name="tokenHint">The last characters of the token, shown to recognise it.</param>
    /// <param name="expiresAt">The expiry instant (UTC), or <see langword="null"/> when it does not expire.</param>
    public ScimToken(string tokenHash, string tokenHint, DateTime? expiresAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHint);
        TokenHash = tokenHash;
        TokenHint = tokenHint;
        ExpiresAt = expiresAt;
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the hash of the token.
    /// </summary>
    public string TokenHash { get; }

    /// <summary>
    /// Gets the hint of the token.
    /// </summary>
    public string TokenHint { get; }

    /// <summary>
    /// Gets the expiry instant (UTC).
    /// </summary>
    public DateTime? ExpiresAt { get; }

    /// <summary>
    /// Gets the instant the token was last used.
    /// </summary>
    public DateTime? LastUsedAt { get; private set; }

    /// <summary>
    /// Gets the instant the token was revoked.
    /// </summary>
    public DateTime? RevokedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Determines whether the token can still be used.
    /// </summary>
    /// <param name="now">The reference instant (UTC).</param>
    /// <returns><see langword="true"/> when not revoked and not expired.</returns>
    public bool IsActive(DateTime now) => RevokedAt is null && (ExpiresAt is null || ExpiresAt > now);

    /// <summary>
    /// Revokes the token.
    /// </summary>
    /// <param name="now">The instant (UTC).</param>
    public void Revoke(DateTime now) => RevokedAt ??= now;

    /// <summary>
    /// Records a use of the token.
    /// </summary>
    /// <param name="now">The instant (UTC).</param>
    public void Touch(DateTime now) => LastUsedAt = now;
}

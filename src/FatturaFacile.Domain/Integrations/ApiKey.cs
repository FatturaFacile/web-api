// <copyright file="ApiKey.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Integrations;

/// <summary>
/// A tenant API key for machine access (Laravel "ApiKey", table "api_keys"). Only the SHA-256 hash of the token is
/// stored; revoking keeps the record for the audit trail.
/// </summary>
public sealed class ApiKey : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the first characters of the token, to recognize the key.</summary>
    public string Prefix { get; set; } = string.Empty;

    /// <summary>Gets or sets the lower-case hexadecimal SHA-256 hash of the token.</summary>
    public string KeyHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the scopes (see <see cref="ApiKeyScopes"/>).</summary>
    [SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "Mapped by the JSON string list converter.")]
    public List<string> Scopes { get; set; } = [];

    /// <summary>Gets or sets the moment the key stops working, if any.</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Gets or sets the last authenticated use (updated at most once a minute).</summary>
    public DateTime? LastUsedAt { get; set; }

    /// <summary>Gets or sets the revocation moment, if revoked.</summary>
    public DateTime? RevokedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Determines whether the key may authenticate.</summary>
    /// <param name="utcNow">The current moment.</param>
    /// <returns><see langword="true"/> when the key is neither revoked nor expired.</returns>
    public bool IsUsable(DateTime utcNow) => RevokedAt is null && (ExpiresAt is null || ExpiresAt > utcNow);
}

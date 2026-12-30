// <copyright file="ApiKeyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations;

/// <summary>An API key without its secret.</summary>
public record ApiKeyDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the first characters of the token.</summary>
    public string Prefix { get; init; } = string.Empty;

    /// <summary>Gets the scopes.</summary>
    public IReadOnlyList<string> Scopes { get; init; } = [];

    /// <summary>Gets the status: "active" or "revoked".</summary>
    public string Status { get; init; } = ApiKeyStatuses.Active;

    /// <summary>Gets the expiry, if any.</summary>
    public DateTime? ExpiresAt { get; init; }

    /// <summary>Gets the last use.</summary>
    public DateTime? LastUsedAt { get; init; }

    /// <summary>Gets the revocation moment.</summary>
    public DateTime? RevokedAt { get; init; }

    /// <summary>Gets the user who created the key.</summary>
    public Guid? CreatedBy { get; init; }

    /// <summary>Gets the creation moment.</summary>
    public DateTime? CreatedAt { get; init; }
}

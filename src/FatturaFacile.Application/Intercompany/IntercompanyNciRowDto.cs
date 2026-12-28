// <copyright file="IntercompanyNciRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The non-controlling interests of an entity.
/// </summary>
public sealed record IntercompanyNciRowDto
{
    /// <summary>Gets the entity.</summary>
    public Guid MemberTenantId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the share held by the group.</summary>
    public string OwnershipPercentage { get; init; } = string.Empty;

    /// <summary>Gets the share of the other owners.</summary>
    public string NciPercentage { get; init; } = string.Empty;

    /// <summary>Gets the consolidation method.</summary>
    public string ConsolidationMethod { get; init; } = string.Empty;

    /// <summary>Gets the net assets of the entity, result included.</summary>
    public string NetAssets { get; init; } = string.Empty;

    /// <summary>Gets the non-controlling share of the net assets.</summary>
    public string NciNetAssets { get; init; } = string.Empty;

    /// <summary>Gets the result attributable to the non-controlling interests.</summary>
    public string NciProfit { get; init; } = string.Empty;

    /// <summary>Gets the non-controlling net assets before the result.</summary>
    public string NciOpening { get; init; } = string.Empty;

    /// <summary>Gets the movement of the period.</summary>
    public string NciMovement { get; init; } = string.Empty;
}

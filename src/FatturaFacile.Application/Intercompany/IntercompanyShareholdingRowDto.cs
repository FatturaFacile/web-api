// <copyright file="IntercompanyShareholdingRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// An entity of the scope with its shares.
/// </summary>
public sealed record IntercompanyShareholdingRowDto
{
    /// <summary>Gets the entity.</summary>
    public Guid MemberTenantId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the holder, if any.</summary>
    public Guid? HolderTenantId { get; init; }

    /// <summary>Gets the directly held share.</summary>
    public string DirectPercentage { get; init; } = string.Empty;

    /// <summary>Gets the share through the holders.</summary>
    public string EffectivePercentage { get; init; } = string.Empty;

    /// <summary>Gets the voting share: the capital held directly, the group stores no voting rights.</summary>
    public string VotingPercentage { get; init; } = string.Empty;

    /// <summary>Gets the consolidation method.</summary>
    public string ConsolidationMethod { get; init; } = string.Empty;

    /// <summary>Gets the share of the balances that is consolidated.</summary>
    public string ConsolidationShare { get; init; } = string.Empty;

    /// <summary>Gets the currency of the entity.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the basis of the ledger window.</summary>
    public string ConsolidationBasis { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it is the parent.</summary>
    public bool IsParent { get; init; }
}

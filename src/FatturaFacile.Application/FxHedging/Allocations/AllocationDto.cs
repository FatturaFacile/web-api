// <copyright file="AllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Allocations;

/// <summary>The allocation of a contract to an invoice or an order.</summary>
public sealed record AllocationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; init; }

    /// <summary>Gets the type of the document.</summary>
    public string ItemType { get; init; } = string.Empty;

    /// <summary>Gets the document.</summary>
    public Guid ItemId { get; init; }

    /// <summary>Gets the number of the document.</summary>
    public string? ItemReference { get; init; }

    /// <summary>Gets the currency of the document.</summary>
    public string ItemCurrency { get; init; } = string.Empty;

    /// <summary>Gets the due day of the document.</summary>
    public DateOnly? ItemDueDate { get; init; }

    /// <summary>Gets the amount in the currency of the document.</summary>
    public decimal AllocatedAmount { get; init; }

    /// <summary>Gets the equivalent in the buy currency of the contract.</summary>
    public decimal AllocatedNotional { get; init; }

    /// <summary>Gets the locked-in rate.</summary>
    public decimal LockedRate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the amount settled.</summary>
    public decimal SettledAmount { get; init; }

    /// <summary>Gets the settlement day.</summary>
    public DateOnly? SettlementDate { get; init; }

    /// <summary>Gets the spot rate of the settlement.</summary>
    public decimal? SettlementSpotRate { get; init; }

    /// <summary>Gets the hedged value in the reporting currency.</summary>
    public decimal? HedgedValueReporting { get; init; }

    /// <summary>Gets the unhedged value in the reporting currency.</summary>
    public decimal? UnhedgedValueReporting { get; init; }

    /// <summary>Gets the realised result in the reporting currency.</summary>
    public decimal? RealizedResult { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}

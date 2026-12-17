// <copyright file="MrpShortageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>The shortage of an item found by a run.</summary>
public sealed record MrpShortageDto
{
    /// <summary>Gets the shortage.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the run.</summary>
    public Guid MrpRunId { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string? ItemCode { get; init; }

    /// <summary>Gets the item name.</summary>
    public string? ItemName { get; init; }

    /// <summary>Gets the first day short.</summary>
    public DateOnly RequiredDate { get; init; }

    /// <summary>Gets the demand.</summary>
    public decimal GrossRequirement { get; init; }

    /// <summary>Gets the free stock.</summary>
    public decimal AvailableInventory { get; init; }

    /// <summary>Gets the expected receipts.</summary>
    public decimal ScheduledReceipts { get; init; }

    /// <summary>Gets the safety stock.</summary>
    public decimal SafetyStock { get; init; }

    /// <summary>Gets the missing quantity.</summary>
    public decimal NetShortage { get; init; }

    /// <summary>Gets the action.</summary>
    public string RecommendedAction { get; init; } = string.Empty;
}

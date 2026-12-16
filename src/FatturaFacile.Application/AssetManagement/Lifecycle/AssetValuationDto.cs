// <copyright file="AssetValuationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>A revaluation, impairment or impairment reversal of an asset (Laravel "AssetValuationResource").</summary>
public sealed record AssetValuationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the valuation number.</summary>
    public string ValuationNumber { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string ValuationType { get; init; } = string.Empty;

    /// <summary>Gets the date of the valuation.</summary>
    public DateOnly ValuationDate { get; init; }

    /// <summary>Gets the carrying amount before.</summary>
    public string? CarryingAmountBefore { get; init; }

    /// <summary>Gets the fair value.</summary>
    public string? FairValue { get; init; }

    /// <summary>Gets the value in use.</summary>
    public string? ValueInUse { get; init; }

    /// <summary>Gets the recoverable amount.</summary>
    public string? RecoverableAmount { get; init; }

    /// <summary>Gets the signed adjustment.</summary>
    public string? AdjustmentAmount { get; init; }

    /// <summary>Gets the signed part of the adjustment that goes to the revaluation reserve.</summary>
    public string? RevaluationReserveDelta { get; init; }

    /// <summary>Gets the part of the adjustment that goes to profit or loss.</summary>
    public string? ImpairmentLossAmount { get; init; }

    /// <summary>Gets the carrying amount after.</summary>
    public string? CarryingAmountAfter { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the journal entry the valuation was posted to.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets a value indicating whether an approval workflow locks the valuation.</summary>
    public bool IsLocked { get; init; }

    /// <summary>Gets the appraiser.</summary>
    public string? AppraiserName { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }
}

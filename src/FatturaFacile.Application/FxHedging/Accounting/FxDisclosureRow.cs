// <copyright file="FxDisclosureRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Accounting;

/// <summary>One derivative of the year-end disclosure, shown with its last valuation of the year.</summary>
public sealed record FxDisclosureRow
{
    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; init; }

    /// <summary>Gets the contract code.</summary>
    public string ContractCode { get; init; } = string.Empty;

    /// <summary>Gets the instrument.</summary>
    public string InstrumentType { get; init; } = string.Empty;

    /// <summary>Gets the accounting designation.</summary>
    public string HedgePurpose { get; init; } = string.Empty;

    /// <summary>Gets the currency bought.</summary>
    public string BuyCurrency { get; init; } = string.Empty;

    /// <summary>Gets the currency sold.</summary>
    public string SellCurrency { get; init; } = string.Empty;

    /// <summary>Gets the notional in the buy currency.</summary>
    public decimal NotionalAmount { get; init; }

    /// <summary>Gets the maturity day.</summary>
    public DateOnly MaturityDate { get; init; }

    /// <summary>Gets the underlying, the description of the hedged item.</summary>
    public string? Underlying { get; init; }

    /// <summary>Gets the day of the last valuation of the year.</summary>
    public DateOnly ValuationDate { get; init; }

    /// <summary>Gets the fair value.</summary>
    public decimal FairValue { get; init; }

    /// <summary>Gets the carrying amount.</summary>
    public decimal CarryingAmount { get; init; }

    /// <summary>Gets the effective portion.</summary>
    public decimal EffectivePortion { get; init; }

    /// <summary>Gets the ineffective portion.</summary>
    public decimal IneffectivePortion { get; init; }

    /// <summary>Gets the fair value hierarchy level.</summary>
    public string HierarchyLevel { get; init; } = string.Empty;

    /// <summary>Gets the hedge reserve at the start of the year.</summary>
    public decimal ReserveOpening { get; init; }

    /// <summary>Gets the movement of the hedge reserve in the year.</summary>
    public decimal ReserveMovement { get; init; }

    /// <summary>Gets the hedge reserve at the end of the year.</summary>
    public decimal ReserveClosing { get; init; }
}

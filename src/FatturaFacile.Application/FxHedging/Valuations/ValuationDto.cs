// <copyright file="ValuationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Valuations;

/// <summary>A mark-to-market valuation of a contract.</summary>
public sealed record ValuationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; init; }

    /// <summary>Gets the day of the valuation.</summary>
    public DateOnly ValuationDate { get; init; }

    /// <summary>Gets the spot rate used.</summary>
    public decimal SpotRate { get; init; }

    /// <summary>Gets the forward rate of the maturity.</summary>
    public decimal ForwardRate { get; init; }

    /// <summary>Gets the discount factor.</summary>
    public decimal DiscountFactor { get; init; }

    /// <summary>Gets the fair value in the sell currency.</summary>
    public decimal FairValueSellCurrency { get; init; }

    /// <summary>Gets the fair value in the reporting currency.</summary>
    public decimal FairValue { get; init; }

    /// <summary>Gets the carrying amount.</summary>
    public decimal CarryingAmount { get; init; }

    /// <summary>Gets the fair value of the hypothetical derivative.</summary>
    public decimal HypotheticalFairValue { get; init; }

    /// <summary>Gets the effective portion.</summary>
    public decimal EffectivePortion { get; init; }

    /// <summary>Gets the ineffective portion.</summary>
    public decimal IneffectivePortion { get; init; }

    /// <summary>Gets the dollar-offset ratio in percent.</summary>
    public decimal? OffsetRatio { get; init; }

    /// <summary>Gets a value indicating whether the ratio lies in the 80 to 125 percent corridor.</summary>
    public bool? WithinCorridor { get; init; }

    /// <summary>Gets a value indicating whether the forward comes from observable points.</summary>
    public bool MarketObservable { get; init; }

    /// <summary>Gets the fair value hierarchy level.</summary>
    public string HierarchyLevel { get; init; } = string.Empty;

    /// <summary>Gets the reporting currency.</summary>
    public string ReportingCurrency { get; init; } = string.Empty;
}

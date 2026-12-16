// <copyright file="ContractDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>An FX derivative contract.</summary>
public sealed record ContractDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the owning company.</summary>
    public Guid? CompanyId { get; init; }

    /// <summary>Gets the contract code.</summary>
    public string ContractCode { get; init; } = string.Empty;

    /// <summary>Gets the bank counterparty.</summary>
    public Guid? BankCounterpartyId { get; init; }

    /// <summary>Gets the name of the bank counterparty.</summary>
    public string? BankCounterpartyName { get; init; }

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

    /// <summary>Gets the contract rate.</summary>
    public decimal ForwardStrikeRate { get; init; }

    /// <summary>Gets the spot rate at inception.</summary>
    public decimal? SpotRateAtInception { get; init; }

    /// <summary>Gets the swap points.</summary>
    public decimal SwapPoints { get; init; }

    /// <summary>Gets the cap of a collar.</summary>
    public decimal? OptionCapRate { get; init; }

    /// <summary>Gets the floor of a collar.</summary>
    public decimal? OptionFloorRate { get; init; }

    /// <summary>Gets the trade date.</summary>
    public DateOnly TradeDate { get; init; }

    /// <summary>Gets the value date.</summary>
    public DateOnly ValueDate { get; init; }

    /// <summary>Gets the maturity date.</summary>
    public DateOnly MaturityDate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction whose accounting standard applies.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the reporting currency.</summary>
    public string ReportingCurrency { get; init; } = string.Empty;

    /// <summary>Gets the description of the hedged item.</summary>
    public string? HedgedItemDescription { get; init; }

    /// <summary>Gets the hedge documentation.</summary>
    public string? HedgeDocumentation { get; init; }

    /// <summary>Gets the notional allocated to commercial items.</summary>
    public decimal AllocatedNotional { get; init; }

    /// <summary>Gets the notional settled so far.</summary>
    public decimal SettledNotional { get; init; }

    /// <summary>Gets the cumulative fair value in the reporting currency.</summary>
    public decimal MarkToMarketFairValue { get; init; }

    /// <summary>Gets the carrying amount in the reporting currency.</summary>
    public decimal CarryingAmount { get; init; }

    /// <summary>Gets the day of the last valuation.</summary>
    public DateOnly? LastMtmValuationDate { get; init; }

    /// <summary>Gets the effective portion of the valuation.</summary>
    public decimal EffectivePortionMtm { get; init; }

    /// <summary>Gets the ineffective portion of the valuation.</summary>
    public decimal IneffectivePortionMtm { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the time of the last change.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets the percentage of the notional that is allocated, two decimals.</summary>
    public decimal AllocatedPercentage { get; init; }

    /// <summary>Gets the notional that is not settled yet.</summary>
    public decimal RemainingNotional { get; init; }
}

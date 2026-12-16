// <copyright file="ContractFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>The fields shared by the creation and the change of a contract.</summary>
public abstract record ContractFields
{
    /// <summary>Gets the contract code; absent generates the next one.</summary>
    public Optional<string?> ContractCode { get; init; }

    /// <summary>Gets the company the contract belongs to.</summary>
    public Optional<Guid?> CompanyId { get; init; }

    /// <summary>Gets the bank counterparty.</summary>
    public Optional<Guid?> BankCounterpartyId { get; init; }

    /// <summary>Gets the name of the bank counterparty.</summary>
    public Optional<string?> BankCounterpartyName { get; init; }

    /// <summary>Gets the instrument.</summary>
    public Optional<string?> InstrumentType { get; init; }

    /// <summary>Gets the accounting designation.</summary>
    public Optional<string?> HedgePurpose { get; init; }

    /// <summary>Gets the currency bought.</summary>
    public Optional<string?> BuyCurrency { get; init; }

    /// <summary>Gets the currency sold.</summary>
    public Optional<string?> SellCurrency { get; init; }

    /// <summary>Gets the notional in the buy currency.</summary>
    public Optional<decimal?> NotionalAmount { get; init; }

    /// <summary>Gets the contract rate; absent derives it from the spot and the points, or from the collar.</summary>
    public Optional<decimal?> ForwardStrikeRate { get; init; }

    /// <summary>Gets the spot rate at inception.</summary>
    public Optional<decimal?> SpotRateAtInception { get; init; }

    /// <summary>Gets the swap points.</summary>
    public Optional<decimal?> SwapPoints { get; init; }

    /// <summary>Gets the cap of a collar.</summary>
    public Optional<decimal?> OptionCapRate { get; init; }

    /// <summary>Gets the floor of a collar.</summary>
    public Optional<decimal?> OptionFloorRate { get; init; }

    /// <summary>Gets the trade date.</summary>
    public Optional<DateOnly?> TradeDate { get; init; }

    /// <summary>Gets the value date.</summary>
    public Optional<DateOnly?> ValueDate { get; init; }

    /// <summary>Gets the maturity date.</summary>
    public Optional<DateOnly?> MaturityDate { get; init; }

    /// <summary>Gets the description of the hedged item.</summary>
    public Optional<string?> HedgedItemDescription { get; init; }

    /// <summary>Gets the hedge documentation.</summary>
    public Optional<string?> HedgeDocumentation { get; init; }
}

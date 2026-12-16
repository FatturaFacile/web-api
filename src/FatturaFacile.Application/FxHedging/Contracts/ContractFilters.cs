// <copyright file="ContractFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>The filters of the list of contracts; like in Laravel an empty or unreadable one is ignored.</summary>
public sealed record ContractFilters
{
    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the instrument.</summary>
    public string? InstrumentType { get; init; }

    /// <summary>Gets the accounting designation.</summary>
    public string? HedgePurpose { get; init; }

    /// <summary>Gets the currency bought.</summary>
    public string? BuyCurrency { get; init; }

    /// <summary>Gets the currency sold.</summary>
    public string? SellCurrency { get; init; }

    /// <summary>Gets the first maturity day.</summary>
    public string? MaturityFrom { get; init; }

    /// <summary>Gets the last maturity day.</summary>
    public string? MaturityTo { get; init; }
}

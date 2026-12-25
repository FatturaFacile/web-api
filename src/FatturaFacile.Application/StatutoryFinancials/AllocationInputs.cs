// <copyright file="AllocationInputs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>What the company wants to do with the result.</summary>
public sealed record AllocationInputs
{
    /// <summary>Gets the dividends.</summary>
    public decimal? Dividends { get; init; }

    /// <summary>Gets the allocation to other reserves.</summary>
    public decimal? OtherReserves { get; init; }

    /// <summary>Gets the result carried forward from before, instead of the ledger figure.</summary>
    public decimal? CarriedForward { get; init; }
}

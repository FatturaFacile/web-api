// <copyright file="ParallelBookDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>The parameters and the values of one book in the parallel comparison.</summary>
public sealed record ParallelBookDto
{
    /// <summary>Gets the ledger type.</summary>
    public string LedgerType { get; init; } = string.Empty;

    /// <summary>Gets the fiscal regime.</summary>
    public string? FiscalRegime { get; init; }

    /// <summary>Gets the fiscal rate the book follows.</summary>
    public Guid? FiscalRateId { get; init; }

    /// <summary>Gets the depreciation method.</summary>
    public string DepreciationMethod { get; init; } = string.Empty;

    /// <summary>Gets the yearly rate in percent (the one of the book, else derived from the useful life).</summary>
    public string RatePercent { get; init; } = string.Empty;

    /// <summary>Gets the useful life in months.</summary>
    public int UsefulLifeMonths { get; init; }

    /// <summary>Gets the first period convention.</summary>
    public string? ProRataConvention { get; init; }

    /// <summary>Gets a value indicating whether the first year takes half of the yearly rate.</summary>
    public bool FirstYearHalfRate { get; init; }

    /// <summary>Gets a value indicating whether the whole cost is expensed at once.</summary>
    public bool ImmediateExpensing { get; init; }

    /// <summary>Gets a value indicating whether a declining balance switches to straight line.</summary>
    public bool SwitchToStraightLine { get; init; }

    /// <summary>Gets the memorandum value.</summary>
    public string? ProMemoriaValue { get; init; }

    /// <summary>Gets the cost basis.</summary>
    public string Cost { get; init; } = string.Empty;

    /// <summary>Gets the accumulated depreciation.</summary>
    public string AccumulatedDepreciation { get; init; } = string.Empty;

    /// <summary>Gets the net book value.</summary>
    public string NetBookValue { get; init; } = string.Empty;
}

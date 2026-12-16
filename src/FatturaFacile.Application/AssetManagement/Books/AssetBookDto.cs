// <copyright file="AssetBookDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Books;

/// <summary>A parallel depreciation book of an asset with decimal strings for the amounts (Laravel "AssetBookResource").</summary>
public sealed record AssetBookDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the ledger type.</summary>
    public string LedgerType { get; init; } = string.Empty;

    /// <summary>Gets the depreciation method.</summary>
    public string DepreciationMethod { get; init; } = string.Empty;

    /// <summary>Gets the useful life in months.</summary>
    public int? UsefulLifeMonths { get; init; }

    /// <summary>Gets the yearly rate in percent.</summary>
    public string? RatePercent { get; init; }

    /// <summary>Gets the declining balance factor.</summary>
    public string? DecliningBalanceFactor { get; init; }

    /// <summary>Gets the first period convention.</summary>
    public string? ProRataConvention { get; init; }

    /// <summary>Gets the date the depreciation starts.</summary>
    public DateOnly? DepreciationStartDate { get; init; }

    /// <summary>Gets the cost basis.</summary>
    public string? Cost { get; init; }

    /// <summary>Gets the salvage value.</summary>
    public string? SalvageValue { get; init; }

    /// <summary>Gets the depreciable base.</summary>
    public string? DepreciableBase { get; init; }

    /// <summary>Gets the accumulated depreciation.</summary>
    public string? AccumulatedDepreciation { get; init; }

    /// <summary>Gets the net book value.</summary>
    public string? NetBookValue { get; init; }

    /// <summary>Gets the units the asset is expected to produce in its life.</summary>
    public string? TotalExpectedUnits { get; init; }

    /// <summary>Gets the units consumed so far.</summary>
    public string? ConsumedUnits { get; init; }

    /// <summary>Gets the code of the last depreciated period.</summary>
    public string? LastPeriodCode { get; init; }

    /// <summary>Gets a value indicating whether the book is fully depreciated.</summary>
    public bool IsFullyDepreciated { get; init; }

    /// <summary>Gets a value indicating whether the book is posted to the general ledger.</summary>
    public bool PostsToGl { get; init; }

    /// <summary>Gets the fiscal regime.</summary>
    public string? FiscalRegime { get; init; }

    /// <summary>Gets the fiscal rate the book follows.</summary>
    public Guid? FiscalRateId { get; init; }

    /// <summary>Gets a value indicating whether a declining balance switches to straight line.</summary>
    public bool SwitchToStraightLine { get; init; }

    /// <summary>Gets a value indicating whether the whole cost is expensed at once.</summary>
    public bool ImmediateExpensing { get; init; }

    /// <summary>Gets a value indicating whether the first year takes half of the yearly rate.</summary>
    public bool FirstYearHalfRate { get; init; }

    /// <summary>Gets the memorandum value.</summary>
    public string? ProMemoriaValue { get; init; }

    /// <summary>Gets the total of the impairment losses of the book.</summary>
    public string? ImpairmentLossTotal { get; init; }
}

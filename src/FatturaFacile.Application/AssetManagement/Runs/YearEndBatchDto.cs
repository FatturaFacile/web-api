// <copyright file="YearEndBatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>The result of the year-end depreciation batch.</summary>
public sealed record YearEndBatchDto
{
    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the statutory (civil) run.</summary>
    public DepreciationRunDto StatutoryRun { get; init; } = new();

    /// <summary>Gets the tax run.</summary>
    public DepreciationRunDto TaxRun { get; init; } = new();

    /// <summary>Gets the civil total, with two decimals.</summary>
    public string CivilTotal { get; init; } = "0.00";

    /// <summary>Gets the fiscal total, with two decimals.</summary>
    public string FiscalTotal { get; init; } = "0.00";

    /// <summary>Gets the fiscal total less the civil total, with two decimals.</summary>
    public string TemporaryDifference { get; init; } = "0.00";

    /// <summary>Gets the journal entries the statutory run posted.</summary>
    public IReadOnlyList<Guid> JournalEntryIds { get; init; } = [];
}

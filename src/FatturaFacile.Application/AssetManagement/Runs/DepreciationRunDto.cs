// <copyright file="DepreciationRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>A depreciation run (Laravel "DepreciationRunResource").</summary>
public sealed record DepreciationRunDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the run number.</summary>
    public string RunNumber { get; init; } = string.Empty;

    /// <summary>Gets the period code.</summary>
    public string PeriodCode { get; init; } = string.Empty;

    /// <summary>Gets the period type.</summary>
    public string PeriodType { get; init; } = string.Empty;

    /// <summary>Gets the ledger type.</summary>
    public string LedgerType { get; init; } = string.Empty;

    /// <summary>Gets the number of assets that were charged.</summary>
    public int AssetsProcessedCount { get; init; }

    /// <summary>Gets the total of the charges, with two decimals.</summary>
    public string? TotalDepreciationAmount { get; init; }

    /// <summary>Gets the status: running, calculated or posted.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when the run started.</summary>
    public DateTime? ExecutedAt { get; init; }

    /// <summary>Gets when the run was posted to the general ledger.</summary>
    public DateTime? PostedAt { get; init; }

    /// <summary>Gets the summary of the run.</summary>
    public JsonElement? SummaryMetrics { get; init; }
}

// <copyright file="DepreciationScheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>The depreciation of an asset book for one period (Laravel "DepreciationScheduleResource").</summary>
public sealed record DepreciationScheduleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the depreciation run that produced the row.</summary>
    public Guid? RunId { get; init; }

    /// <summary>Gets the ledger type.</summary>
    public string LedgerType { get; init; } = string.Empty;

    /// <summary>Gets the period code.</summary>
    public string PeriodCode { get; init; } = string.Empty;

    /// <summary>Gets the period type.</summary>
    public string PeriodType { get; init; } = string.Empty;

    /// <summary>Gets the depreciation method.</summary>
    public string DepreciationMethod { get; init; } = string.Empty;

    /// <summary>Gets the book value at the start of the period.</summary>
    public string? OpeningBookValue { get; init; }

    /// <summary>Gets the charge of the period.</summary>
    public string? DepreciationAmount { get; init; }

    /// <summary>Gets the book value at the end of the period.</summary>
    public string? ClosingBookValue { get; init; }

    /// <summary>Gets the accumulated depreciation.</summary>
    public string? AccumulatedDepreciation { get; init; }

    /// <summary>Gets the units produced in the period.</summary>
    public string? UnitsProduced { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the journal entry the charge was posted to.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets when the charge was calculated.</summary>
    public DateTime? CalculatedAt { get; init; }

    /// <summary>Gets when the charge was posted.</summary>
    public DateTime? PostedAt { get; init; }
}

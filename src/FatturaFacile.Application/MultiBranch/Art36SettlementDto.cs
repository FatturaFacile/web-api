// <copyright file="Art36SettlementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The periodic VAT settlement of the separate activities.</summary>
public sealed record Art36SettlementDto
{
    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the periodicity.</summary>
    public string PeriodType { get; init; } = string.Empty;

    /// <summary>Gets the month or quarter.</summary>
    public int Period { get; init; }

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly PeriodFrom { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly PeriodTo { get; init; }

    /// <summary>Gets the ledger of every activity.</summary>
    public IReadOnlyList<Art36ActivityLedgerDto> Activities { get; init; } = [];

    /// <summary>Gets the consolidated figures.</summary>
    public required Art36ConsolidatedDto Consolidated { get; init; }
}

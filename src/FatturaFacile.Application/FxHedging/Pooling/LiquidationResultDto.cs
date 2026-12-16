// <copyright file="LiquidationResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The result of a quarterly liquidation, posted or simulated.</summary>
public sealed record LiquidationResultDto
{
    /// <summary>Gets the liquidation; <see langword="null"/> for a simulation.</summary>
    public Guid? LiquidationId { get; init; }

    /// <summary>Gets the journal entry; <see langword="null"/> for a simulation.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the pool.</summary>
    public Guid PoolId { get; init; }

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the quarter.</summary>
    public int Quarter { get; init; }

    /// <summary>Gets the first day of the quarter.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the last day of the quarter.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets a value indicating whether the liquidation was only simulated.</summary>
    public bool Simulated { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the note of every participant.</summary>
    public IReadOnlyList<LiquidationNoteDto> Lines { get; init; } = [];

    /// <summary>Gets the totals.</summary>
    public LiquidationTotalsDto Totals { get; init; } = new();

    /// <summary>Gets the number of rates outside the safe harbour.</summary>
    public int SafeHarbourBreaches { get; init; }
}

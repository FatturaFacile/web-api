// <copyright file="LiquidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>A posted quarterly liquidation with its notes.</summary>
public sealed record LiquidationDto
{
    /// <summary>Gets the liquidation.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the pool.</summary>
    public Guid PoolId { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the quarter.</summary>
    public int Quarter { get; init; }

    /// <summary>Gets the first day of the quarter.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the last day of the quarter.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the interest the pool owes.</summary>
    public decimal TotalCreditInterest { get; init; }

    /// <summary>Gets the interest the participants owe.</summary>
    public decimal TotalDebitInterest { get; init; }

    /// <summary>Gets the number of rates outside the safe harbour.</summary>
    public int SafeHarbourBreaches { get; init; }

    /// <summary>Gets the journal entry of the ledger.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the moment the liquidation was posted.</summary>
    public DateTime? PostedAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public IReadOnlyList<LiquidationLineDto> Lines { get; init; } = [];
}

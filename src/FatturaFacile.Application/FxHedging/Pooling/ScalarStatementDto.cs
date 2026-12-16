// <copyright file="ScalarStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The scalar statement (estratto conto scalare) of the intercompany current account of a participant for a period.</summary>
public sealed record ScalarStatementDto
{
    /// <summary>Gets the pool.</summary>
    public Guid PoolId { get; init; }

    /// <summary>Gets the participant.</summary>
    public Guid ParticipantId { get; init; }

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the day count convention.</summary>
    public string DayCountConvention { get; init; } = string.Empty;

    /// <summary>Gets the lending rate, in percent.</summary>
    public decimal CreditRate { get; init; }

    /// <summary>Gets the borrowing rate, in percent.</summary>
    public decimal DebitRate { get; init; }

    /// <summary>Gets the balance the day before the period.</summary>
    public decimal OpeningBalance { get; init; }

    /// <summary>Gets the movements of the period.</summary>
    public IReadOnlyList<ScalarMovementDto> Movements { get; init; } = [];

    /// <summary>Gets the intervals.</summary>
    public IReadOnlyList<ScalarIntervalDto> Intervals { get; init; } = [];

    /// <summary>Gets the credit numbers (numeri creditori).</summary>
    public decimal CreditorNumbers { get; init; }

    /// <summary>Gets the debit numbers (numeri debitori).</summary>
    public decimal DebtorNumbers { get; init; }

    /// <summary>Gets the interest on the credit numbers.</summary>
    public decimal CreditInterest { get; init; }

    /// <summary>Gets the interest on the debit numbers.</summary>
    public decimal DebitInterest { get; init; }

    /// <summary>Gets the net interest, positive when the pool owes the participant.</summary>
    public decimal NetInterest { get; init; }

    /// <summary>Gets the balance at the end of the period.</summary>
    public decimal ClosingBalance { get; init; }
}

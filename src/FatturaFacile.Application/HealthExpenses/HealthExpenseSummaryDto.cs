// <copyright file="HealthExpenseSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>The totals of the health expenses paid in a year. A check before the export, not a legal return.</summary>
public sealed record HealthExpenseSummaryDto
{
    /// <summary>Gets the payment year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the number of expenses.</summary>
    public int Count { get; init; }

    /// <summary>Gets the number of expenses (the name the web application reads).</summary>
    public int TotalExpenses => Count;

    /// <summary>Gets the total amount.</summary>
    public decimal TotalAmount { get; init; }

    /// <summary>Gets the total amount paid with a traceable method.</summary>
    public decimal TotalTraceableAmount { get; init; }

    /// <summary>Gets the number of expenses whose patient opposed the transmission.</summary>
    public int OpposedCount { get; init; }

    /// <summary>Gets the number of opposed expenses (the name the web application reads).</summary>
    public int TotalOpposed => OpposedCount;

    /// <summary>Gets the number of transmitted expenses; always zero, nothing is transmitted.</summary>
    public int TotalTransmitted { get; init; }

    /// <summary>Gets the number of expenses still to transmit.</summary>
    public int TotalPending => Count - OpposedCount - TotalTransmitted;

    /// <summary>Gets the totals by expense type, ordered by type.</summary>
    public IReadOnlyList<HealthExpenseTypeTotalDto> ByExpenseType { get; init; } = [];
}

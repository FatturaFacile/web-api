// <copyright file="LmJournalEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The accrual of one month.</summary>
public sealed record LmJournalEntryDto
{
    /// <summary>Gets the amount accrued.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the full-time equivalent factor.</summary>
    public decimal FteFactor { get; init; }

    /// <summary>Gets the share of the month the employee was employed.</summary>
    public decimal ServiceFactor { get; init; }

    /// <summary>Gets when the month was accrued.</summary>
    public string CalculatedAt { get; init; } = string.Empty;
}

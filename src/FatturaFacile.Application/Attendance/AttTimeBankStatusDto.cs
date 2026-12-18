// <copyright file="AttTimeBankStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The time bank of an employee: both balances, the latest postings and the telework quota.</summary>
public sealed record AttTimeBankStatusDto
{
    /// <summary>Gets the employee.</summary>
    public AttEmployeeDto Employee { get; init; } = new();

    /// <summary>Gets the balances.</summary>
    public AttTimeBankLedgerDto Ledger { get; init; } = new();

    /// <summary>Gets the latest postings.</summary>
    public IReadOnlyList<AttTimeBankTransactionDto> Transactions { get; init; } = [];

    /// <summary>Gets the meal vouchers of the month.</summary>
    public int MealVouchersMonth { get; init; }

    /// <summary>Gets the telework quota.</summary>
    public AttTeleworkDto Telework { get; init; } = new();
}

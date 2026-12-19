// <copyright file="TravelReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>
/// What the company owes the employee for a trip (per-diem days, mileage claims and the approved reimbursable linked expenses)
/// against the advance already paid.
/// </summary>
public sealed record TravelReconciliationDto
{
    /// <summary>Gets the currency of the trip.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the total of the per-diem days.</summary>
    public decimal PerDiemTotal { get; init; }

    /// <summary>Gets the taxable part of the per-diem days.</summary>
    public decimal PerDiemTaxableTotal { get; init; }

    /// <summary>Gets the total of the mileage claims.</summary>
    public decimal MileageTotal { get; init; }

    /// <summary>Gets the total of the counted expenses.</summary>
    public decimal ExpensesTotal { get; init; }

    /// <summary>Gets what the company owes for the trip.</summary>
    public decimal TotalDue { get; init; }

    /// <summary>Gets the advance asked for or approved.</summary>
    public decimal AdvanceAmount { get; init; }

    /// <summary>Gets the advance actually paid (zero until it is recorded as paid).</summary>
    public decimal AdvancePaid { get; init; }

    /// <summary>Gets the balance: positive is owed to the employee, negative is owed back.</summary>
    public decimal Balance { get; init; }

    /// <summary>Gets the absolute balance.</summary>
    public decimal BalanceAmount { get; init; }

    /// <summary>Gets the direction of the balance (see the balance directions).</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the number of linked expenses still in draft or submitted, which block the reconciliation.</summary>
    public int PendingExpenses { get; init; }

    /// <summary>Gets the number of linked expenses that were rejected.</summary>
    public int RejectedExpenses { get; init; }

    /// <summary>Gets the linked expenses.</summary>
    public IReadOnlyList<TravelLinkedExpenseDto> Expenses { get; init; } = [];
}

// <copyright file="BankReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// A bank reconciliation as the API shows it (Laravel "BankReconciliationResource").
/// </summary>
/// <param name="Id">The reconciliation.</param>
/// <param name="BankAccountId">The bank account.</param>
/// <param name="ReconciliationNumber">The number of the reconciliation.</param>
/// <param name="PeriodStartDate">The first day of the period.</param>
/// <param name="PeriodEndDate">The last day of the period.</param>
/// <param name="BankStatementBalance">The balance the bank states.</param>
/// <param name="GlBookBalance">The balance of the books.</param>
/// <param name="DifferenceAmount">The difference between the two balances.</param>
/// <param name="Status">The status: in progress, completed or approved.</param>
/// <param name="ApprovedBy">The user who approved it.</param>
/// <param name="ApprovedAt">When it was approved.</param>
/// <param name="CreatedAt">When it was created.</param>
public sealed record BankReconciliationDto(
    Guid Id,
    Guid BankAccountId,
    string ReconciliationNumber,
    DateOnly PeriodStartDate,
    DateOnly PeriodEndDate,
    decimal BankStatementBalance,
    decimal GlBookBalance,
    decimal DifferenceAmount,
    string Status,
    Guid? ApprovedBy,
    DateTime? ApprovedAt,
    DateTime? CreatedAt);

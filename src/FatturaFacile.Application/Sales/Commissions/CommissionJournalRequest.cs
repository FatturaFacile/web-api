// <copyright file="CommissionJournalRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// The accrual entry an approved commission statement asks the ledger to book (Laravel "SalesCommissionService::post"): the
/// commission expense against the commissions payable, reversed when the total is negative.
/// </summary>
/// <param name="StatementId">The statement the entry belongs to.</param>
/// <param name="PostingDate">The posting date of the entry: the last day of the period of the statement.</param>
/// <param name="PeriodStart">The first day of the period, for the description of the entry.</param>
/// <param name="Currency">The accounting currency of the amounts.</param>
/// <param name="Amount">The total commission of the statement; negative when the credit notes outweigh the invoices.</param>
/// <param name="ExpenseAccountId">The configured expense account, or <see langword="null"/> when none is configured.</param>
/// <param name="PayableAccountId">The configured payable account, or <see langword="null"/> when none is configured.</param>
public sealed record CommissionJournalRequest(
    Guid StatementId,
    DateOnly PostingDate,
    DateOnly PeriodStart,
    string Currency,
    decimal Amount,
    Guid? ExpenseAccountId,
    Guid? PayableAccountId);

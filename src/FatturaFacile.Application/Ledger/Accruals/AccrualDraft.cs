// <copyright file="AccrualDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// An accrual or deferral to compute and post (the validated fields of Laravel "StoreAccrualRequest").
/// </summary>
/// <param name="AccrualType">The type.</param>
/// <param name="Description">The description.</param>
/// <param name="TotalAmount">The total amount of the cost or revenue.</param>
/// <param name="CoverageStart">The first day of the coverage.</param>
/// <param name="CoverageEnd">The last day of the coverage.</param>
/// <param name="CutoffDate">The cut-off date.</param>
/// <param name="IncomeStatementAccountId">The income statement account.</param>
/// <param name="BalanceSheetAccountId">The balance sheet account.</param>
/// <param name="CostCenterId">The cost center, if any.</param>
public sealed record AccrualDraft(
    string AccrualType,
    string Description,
    decimal TotalAmount,
    DateOnly CoverageStart,
    DateOnly CoverageEnd,
    DateOnly CutoffDate,
    Guid IncomeStatementAccountId,
    Guid BalanceSheetAccountId,
    Guid? CostCenterId);

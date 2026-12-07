// <copyright file="BudgetVarianceRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// The budget against the actual postings of one account over the periods of a variance report.
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="Budget">The budgeted amount with four decimals.</param>
/// <param name="Actual">The posted amount on the natural side of the account, with four decimals.</param>
/// <param name="Variance">The actual less the budget, with four decimals.</param>
/// <param name="VariancePercent">The variance as a percentage of the budget with two decimals; <see langword="null"/> when the budget is zero.</param>
/// <param name="Favorable">Whether the variance is favorable: more than budget for a revenue, not more for a cost.</param>
public sealed record BudgetVarianceRowDto(
    Guid AccountId,
    string AccountCode,
    string AccountName,
    string AccountType,
    string Budget,
    string Actual,
    string Variance,
    string? VariancePercent,
    bool Favorable);

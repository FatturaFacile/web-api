// <copyright file="BudgetActual.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// The postings of one account and cost center in one period of a fiscal year, in the accounting currency.
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="CostCenterId">The cost center of the lines, if any.</param>
/// <param name="PeriodNumber">The period, from 1 to 12 (the adjustment period counts as 12).</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
public sealed record BudgetActual(Guid AccountId, Guid? CostCenterId, int PeriodNumber, decimal Debit, decimal Credit)
{
    /// <summary>
    /// Gets the amount on the natural side of an account: credit less debit for a credit-normal account, debit less credit otherwise.
    /// </summary>
    /// <param name="normalBalance">The normal balance of the account.</param>
    /// <returns>The amount, positive when the postings go the way the account normally goes.</returns>
    public decimal Natural(string normalBalance) =>
        string.Equals(normalBalance, NormalBalances.Credit, StringComparison.Ordinal) ? Credit - Debit : Debit - Credit;
}

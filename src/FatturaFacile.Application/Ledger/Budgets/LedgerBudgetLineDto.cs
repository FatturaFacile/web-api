// <copyright file="LedgerBudgetLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// A budget line as the API returns it (Laravel "LedgerBudgetResource" lines).
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="PeriodNumber">The period, from 1 to 12.</param>
/// <param name="Amount">The planned amount with four decimals.</param>
public sealed record LedgerBudgetLineDto(Guid AccountId, Guid? CostCenterId, int PeriodNumber, string Amount)
{
    /// <summary>
    /// Builds the DTO of a budget line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The DTO.</returns>
    public static LedgerBudgetLineDto From(LedgerBudgetLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new LedgerBudgetLineDto(line.AccountId, line.CostCenterId, line.PeriodNumber, AccrualAmounts.Text4(line.Amount));
    }
}

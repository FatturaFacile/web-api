// <copyright file="LedgerBudgetLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A line of a budget (Laravel "LedgerBudgetLine", table "gl_budget_lines"): the planned amount of one account, optionally of one cost
/// center, in one period of the fiscal year.
/// </summary>
/// <param name="budgetId">The budget.</param>
/// <param name="accountId">The account.</param>
/// <param name="costCenterId">The cost center, if any.</param>
/// <param name="periodNumber">The period, from 1 to 12.</param>
/// <param name="amount">The planned amount.</param>
public sealed class LedgerBudgetLine(Guid budgetId, Guid accountId, Guid? costCenterId, int periodNumber, decimal amount) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The first period of a fiscal year.
    /// </summary>
    public const int FirstPeriod = 1;

    /// <summary>
    /// The last period a budget plans.
    /// </summary>
    public const int LastPeriod = 12;

    /// <summary>
    /// The number of decimals of the amounts.
    /// </summary>
    public const int AmountDecimals = 4;

    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the budget.
    /// </summary>
    public Guid BudgetId { get; } = budgetId;

    /// <summary>
    /// Gets the account.
    /// </summary>
    public Guid AccountId { get; } = accountId;

    /// <summary>
    /// Gets the cost center, if any.
    /// </summary>
    public Guid? CostCenterId { get; } = costCenterId;

    /// <summary>
    /// Gets the period number.
    /// </summary>
    public int PeriodNumber { get; } = periodNumber is >= FirstPeriod and <= LastPeriod
        ? periodNumber
        : throw new ArgumentOutOfRangeException(nameof(periodNumber), "A budget plans the periods 1 to 12.");

    /// <summary>
    /// Gets the planned amount.
    /// </summary>
    public decimal Amount { get; } = amount;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

// <copyright file="LedgerBudgetStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Loads a budget with its lines for the handlers that work on one budget: a missing budget (or one of another tenant) is a 404.
/// </summary>
/// <param name="budgets">The budget repository.</param>
/// <param name="lines">The budget line repository.</param>
public sealed class LedgerBudgetStore(IRepository<LedgerBudget> budgets, IRepository<LedgerBudgetLine> lines)
{
    /// <summary>
    /// Loads a budget.
    /// </summary>
    /// <param name="id">The budget identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The budget.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The budget does not exist.</exception>
    public async Task<LedgerBudget> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await budgets.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.Missing();

    /// <summary>
    /// Loads the lines of a budget in order of period, account and cost center.
    /// </summary>
    /// <param name="budgetId">The budget.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<LedgerBudgetLine>> LinesAsync(Guid budgetId, CancellationToken cancellationToken) =>
        [
            .. (await lines.ListAsync(l => l.BudgetId == budgetId, cancellationToken).ConfigureAwait(false))
                .OrderBy(l => l.PeriodNumber)
                .ThenBy(l => l.AccountId)
                .ThenBy(l => l.CostCenterId),
        ];
}

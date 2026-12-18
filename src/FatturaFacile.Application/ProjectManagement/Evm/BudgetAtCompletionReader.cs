// <copyright file="BudgetAtCompletionReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Reads the budget at completion of a project: the approved cost budget, else the latest baseline version.</summary>
/// <param name="budgets">The budgets.</param>
/// <param name="versions">The budget versions.</param>
public sealed class BudgetAtCompletionReader(IRepository<PrjBudget> budgets, IRepository<PrjBudgetVersion> versions)
{
    /// <summary>Reads the budget at completion.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amount; zero without a budget.</returns>
    public async Task<decimal> ReadAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var found = await budgets.ListAsync(b => b.ProjectId == projectId, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return 0m;
        }

        var budget = found[0];
        if (string.Equals(budget.Status, PrjCostVocabulary.Approved, StringComparison.Ordinal))
        {
            return budget.TotalCostBudget;
        }

        var baseline = (await versions.ListAsync(v => v.BudgetId == budget.Id && v.IsBaseline, cancellationToken).ConfigureAwait(false)).OrderByDescending(v => v.VersionNumber).FirstOrDefault();
        return baseline?.TotalCostBudget ?? 0m;
    }
}

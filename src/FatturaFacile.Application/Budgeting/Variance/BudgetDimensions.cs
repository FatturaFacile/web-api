// <copyright file="BudgetDimensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Reads the names of the dimensions of the budget lines.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="costCenters">The cost centers.</param>
/// <param name="projects">The projects.</param>
public sealed class BudgetDimensions(IRepository<LedgerAccount> accounts, IRepository<CostCenter> costCenters, IProjectLookup projects)
{
    /// <summary>The accounts of the ids.</summary>
    /// <param name="ids">The ids.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts by id.</returns>
    public async Task<IReadOnlyDictionary<Guid, BudgetDimension>> AccountsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        Guid[] wanted = [.. ids.Distinct()];
        var rows = await accounts.ListAsync(a => wanted.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(a => a.Id, a => new BudgetDimension(a.AccountCode, a.Name, string.Equals(a.AccountType, LedgerAccountTypes.Revenue, StringComparison.Ordinal)));
    }

    /// <summary>The cost centers of the ids.</summary>
    /// <param name="ids">The ids.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cost centers by id.</returns>
    public async Task<IReadOnlyDictionary<Guid, BudgetDimension>> CostCentersAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        Guid[] wanted = [.. ids.Distinct()];
        var rows = await costCenters.ListAsync(c => wanted.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(c => c.Id, c => new BudgetDimension(c.Code, c.Name));
    }

    /// <summary>The projects of the ids.</summary>
    /// <param name="ids">The ids.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The projects by id (the project number is the code).</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S4457:Parameter validation in \"async\"/\"await\" methods should be done in non-async methods", Justification = "Awaited inline.")]
    public async Task<IReadOnlyDictionary<Guid, BudgetDimension>> ProjectsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        var labels = await projects.LabelsAsync(ids, cancellationToken).ConfigureAwait(false);
        return labels.ToDictionary(l => l.Key, l => new BudgetDimension(l.Value.Number, l.Value.Name));
    }
}

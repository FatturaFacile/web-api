// <copyright file="BudgetSpendDimensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Checks that the optional dimensions of a rule or override exist in the company.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="costCenters">The cost centers.</param>
/// <param name="projects">The projects.</param>
public sealed class BudgetSpendDimensions(IRepository<LedgerAccount> accounts, IRepository<CostCenter> costCenters, IProjectLookup projects)
{
    /// <summary>Refuses a dimension that does not exist.</summary>
    /// <param name="accountId">The account.</param>
    /// <param name="costCenterId">The cost center.</param>
    /// <param name="projectId">The project.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The operation is refused.</exception>
    public async Task EnsureAsync(Guid? accountId, Guid? costCenterId, Guid? projectId, CancellationToken cancellationToken)
    {
        if (accountId is { } account && !await accounts.AnyAsync(a => a.Id == account, cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.AccountMissing();
        }

        if (costCenterId is { } center && !await costCenters.AnyAsync(c => c.Id == center, cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.CostCenterMissing();
        }

        if (projectId is { } project && !await projects.ExistsAsync(project, cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.ProjectMissing();
        }
    }
}

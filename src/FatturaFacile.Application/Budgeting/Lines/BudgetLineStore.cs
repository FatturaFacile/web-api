// <copyright file="BudgetLineStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>
/// The lines of draft versions. A line is identified by account, cost center, project and period. Every change also raises the
/// lock version of the budget version, so a concurrent submission or change is refused instead of interleaving. The project
/// of a line must be a project of the company.
/// </summary>
/// <param name="versions">The versions.</param>
/// <param name="lines">The lines.</param>
/// <param name="accounts">The chart of accounts.</param>
/// <param name="costCenters">The cost centers.</param>
/// <param name="projects">The projects.</param>
/// <param name="executor">The query executor.</param>
public sealed class BudgetLineStore(
    IRepository<BudgetVersion> versions,
    IRepository<BudgetLine> lines,
    IRepository<LedgerAccount> accounts,
    IRepository<CostCenter> costCenters,
    IProjectLookup projects,
    IQueryExecutor executor)
{
    /// <summary>Loads a draft version that is about to be changed.</summary>
    /// <param name="versionId">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The version, marked as changed.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The version does not exist.</exception>
    public async Task<BudgetVersion> OpenDraftAsync(Guid versionId, CancellationToken cancellationToken)
    {
        var version = await versions.GetByIdAsync(versionId, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        BudgetVersionRules.EnsureDraft(version);
        versions.Update(version);
        return version;
    }

    /// <summary>Refuses an account, cost center or project the company does not have.</summary>
    /// <param name="key">The combination.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task of the check.</returns>
    public Task EnsureDimensionsAsync(BudgetLineKey key, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);
        return EnsureDimensionsCoreAsync(key, cancellationToken);
    }

    /// <summary>The lines of a combination in a version.</summary>
    /// <param name="versionId">The version.</param>
    /// <param name="key">The combination.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<BudgetLine>> OfAsync(Guid versionId, BudgetLineKey key, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);
        var (accountId, costCenterId, projectId) = key;
        return executor.ToListAsync(
            lines.Query().Where(l => l.VersionId == versionId && l.AccountId == accountId && l.CostCenterId == costCenterId && l.ProjectId == projectId),
            cancellationToken);
    }

    private async Task EnsureDimensionsCoreAsync(BudgetLineKey key, CancellationToken cancellationToken)
    {
        var accountId = key.AccountId;
        if (!await accounts.AnyAsync(a => a.Id == accountId, cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.AccountMissing();
        }

        if (key.CostCenterId is { } costCenterId && !await costCenters.AnyAsync(c => c.Id == costCenterId, cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.CostCenterMissing();
        }

        if (key.ProjectId is { } projectId && !await projects.ExistsAsync(projectId, cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.ProjectMissing();
        }
    }
}

// <copyright file="BudgetVersionPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Builds the answers of the versions: the counts and total of their lines, and the approval trail.</summary>
/// <param name="lines">The lines.</param>
/// <param name="drivers">The drivers.</param>
/// <param name="approvals">The approval trail.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class BudgetVersionPresenter(
    IRepository<BudgetLine> lines,
    IRepository<BudgetDriver> drivers,
    IRepository<BudgetApproval> approvals,
    IQueryExecutor executor,
    IMapper mapper)
{
    /// <summary>Presents saved versions with their counts.</summary>
    /// <param name="versions">The versions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers by version.</returns>
    public Task<IReadOnlyDictionary<Guid, BudgetVersionDto>> ManyAsync(IReadOnlyCollection<BudgetVersion> versions, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(versions);
        return ManyCoreAsync(versions, cancellationToken);
    }

    /// <summary>Presents one saved version.</summary>
    /// <param name="version">The version.</param>
    /// <param name="withApprovals">Whether to include the approval trail.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public Task<BudgetVersionDto> OneAsync(BudgetVersion version, bool withApprovals, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(version);
        return OneCoreAsync(version, withApprovals, cancellationToken);
    }

    private async Task<BudgetVersionDto> OneCoreAsync(BudgetVersion version, bool withApprovals, CancellationToken cancellationToken)
    {
        var dto = (await ManyCoreAsync([version], cancellationToken).ConfigureAwait(false))[version.Id];
        if (!withApprovals)
        {
            return dto;
        }

        var versionId = version.Id;
        var trail = await executor.ToListAsync(approvals.Query().Where(a => a.VersionId == versionId).OrderBy(a => a.Id), cancellationToken).ConfigureAwait(false);
        return dto with { Approvals = [.. trail.Select(mapper.Map<BudgetApprovalDto>)] };
    }

    private async Task<IReadOnlyDictionary<Guid, BudgetVersionDto>> ManyCoreAsync(IReadOnlyCollection<BudgetVersion> versions, CancellationToken cancellationToken)
    {
        Guid[] ids = [.. versions.Select(v => v.Id)];
        var lineQuery = lines.Query().Where(l => ids.Contains(l.VersionId)).GroupBy(l => l.VersionId)
            .Select(g => new { g.Key, Count = g.Count(), Total = g.Sum(l => l.Amount) });
        var driverQuery = drivers.Query().Where(d => ids.Contains(d.VersionId)).GroupBy(d => d.VersionId)
            .Select(g => new { g.Key, Count = g.Count() });
        var lineFigures = (await executor.ToListAsync(lineQuery, cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Key);
        var driverCounts = (await executor.ToListAsync(driverQuery, cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Key, r => r.Count);

        return versions.ToDictionary(v => v.Id, v =>
        {
            var figures = lineFigures.GetValueOrDefault(v.Id);
            return mapper.Map<BudgetVersionDto>(v) with
            {
                LinesCount = figures?.Count ?? 0,
                TotalAmount = BudgetNumbers.Amount(figures?.Total ?? 0m),
                DriversCount = driverCounts.GetValueOrDefault(v.Id),
            };
        });
    }
}

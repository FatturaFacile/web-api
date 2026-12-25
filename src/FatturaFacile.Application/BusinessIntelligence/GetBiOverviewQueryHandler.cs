// <copyright file="GetBiOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Counts what the caller can open and lists the latest changes and failures.</summary>
/// <param name="dashboards">The dashboards.</param>
/// <param name="queries">The saved queries.</param>
/// <param name="measures">The calculated measures.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="access">Who reaches what.</param>
/// <param name="executor">Runs the queries.</param>
public sealed class GetBiOverviewQueryHandler(
    IRepository<BiDashboard> dashboards,
    IRepository<BiSavedQuery> queries,
    IRepository<BiCalculatedMeasure> measures,
    IRepository<BiSnapshot> snapshots,
    BiAccess access,
    IQueryExecutor executor)
    : IRequestHandler<GetBiOverviewQuery, BiOverviewDto>
{
    private const int Latest = 5;

    /// <inheritdoc/>
    public async Task<BiOverviewDto> Handle(GetBiOverviewQuery request, CancellationToken cancellationToken)
    {
        var boards = access.Visible(dashboards.Query(), BiVocabulary.DashboardResource);
        var saved = access.Visible(queries.Query(), BiVocabulary.SavedQueryResource);
        var recent = await executor.ToListAsync(boards.OrderByDescending(d => d.UpdatedAt).ThenBy(d => d.Id).Take(Latest), cancellationToken).ConfigureAwait(false);
        var savedIds = saved.Select(q => q.Id);
        var failures = snapshots.Query()
            .Where(s => s.Status == BiVocabulary.Failed && s.SourceType == BiVocabulary.SavedQueryResource && savedIds.Contains(s.SourceId))
            .OrderByDescending(s => s.CreatedAt)
            .ThenBy(s => s.Id)
            .Take(Latest);
        var failed = await executor.ToListAsync(failures, cancellationToken).ConfigureAwait(false);
        return new BiOverviewDto(
            await executor.CountAsync(boards, cancellationToken).ConfigureAwait(false),
            await executor.CountAsync(saved, cancellationToken).ConfigureAwait(false),
            await executor.CountAsync(saved.Where(q => q.SnapshotFrequency != null), cancellationToken).ConfigureAwait(false),
            await measures.CountAsync(cancellationToken: cancellationToken).ConfigureAwait(false),
            [.. recent.Select(d => new RecentDashboardDto(d.Id, d.Name, d.UpdatedAt))],
            [.. failed.Select(s => new FailedSnapshotDto(s.Id, s.SourceId, s.TakenOn, s.Error))]);
    }
}

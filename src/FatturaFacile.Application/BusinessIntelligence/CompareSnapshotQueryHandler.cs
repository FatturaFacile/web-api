// <copyright file="CompareSnapshotQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Handles <see cref="CompareSnapshotQuery"/>.</summary>
/// <param name="snapshots">The snapshots.</param>
/// <param name="queries">The saved queries.</param>
/// <param name="access">The access rules.</param>
/// <param name="guard">The guard of the figures.</param>
/// <param name="runner">The query runner.</param>
public sealed class CompareSnapshotQueryHandler(
    IRepository<BiSnapshot> snapshots,
    IRepository<BiSavedQuery> queries,
    BiAccess access,
    SnapshotGuard guard,
    BiQueryRunner runner)
    : IRequestHandler<CompareSnapshotQuery, SnapshotComparisonDto>
{
    /// <inheritdoc/>
    public Task<SnapshotComparisonDto> Handle(CompareSnapshotQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SnapshotComparisonDto> HandleCoreAsync(CompareSnapshotQuery request, CancellationToken cancellationToken)
    {
        var snapshot = await snapshots.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.SnapshotNotFound();
        if (!string.Equals(snapshot.SourceType, BiVocabulary.SavedQueryResource, StringComparison.Ordinal))
        {
            throw BiErrors.SnapshotNotComparable();
        }

        var query = await queries.GetByIdAsync(snapshot.SourceId, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.SavedQueryNotFound();
        _ = await access.RequireViewAsync(query, BiVocabulary.SavedQueryResource, cancellationToken).ConfigureAwait(false);
        var payload = string.Equals(snapshot.Status, BiVocabulary.Ok, StringComparison.Ordinal)
            ? await guard.ReadAsync(snapshot, cancellationToken).ConfigureAwait(false)
            : null;
        var figures = payload ?? throw BiErrors.SnapshotFailed();

        var outcome = await runner.RunAsync(SavedQueryContent.Read(query), cancellationToken).ConfigureAwait(false);
        using var frozen = JsonDocument.Parse(figures);
        var current = JsonSerializer.SerializeToElement(outcome.Result, SnapshotJson.Options);
        return SnapshotComparer.Compare(snapshot.TakenOn, frozen.RootElement.GetProperty("result"), current);
    }
}

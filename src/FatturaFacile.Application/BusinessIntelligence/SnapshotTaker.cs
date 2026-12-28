// <copyright file="SnapshotTaker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BusinessIntelligence;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Freezes the figures of a saved query or of a dashboard with the rights of the caller.</summary>
/// <param name="runner">The query runner.</param>
/// <param name="figures">The dashboard figures.</param>
/// <param name="companies">The company scope.</param>
/// <param name="tenants">The tenant.</param>
public sealed class SnapshotTaker(BiQueryRunner runner, DashboardFigures figures, ICompanyBranchProvider companies, ITenantProvider tenants)
{
    /// <summary>Takes a snapshot; a saved query that cannot run throws, a widget that cannot be drawn keeps its error.</summary>
    /// <param name="source">The saved query or the dashboard.</param>
    /// <param name="trigger">Manual or scheduled.</param>
    /// <param name="takenBy">Who takes it.</param>
    /// <param name="day">The day of the figures.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The snapshot, not yet stored.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The source is neither a saved query nor a dashboard.</exception>
    public Task<BiSnapshot> TakeAsync(IBiShareable source, string trigger, Guid takenBy, DateOnly day, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source switch
        {
            BiSavedQuery query => TakeQueryAsync(query, trigger, takenBy, day, cancellationToken),
            BiDashboard dashboard => TakeDashboardAsync(dashboard, trigger, takenBy, day, cancellationToken),
            _ => throw new ArgumentOutOfRangeException(nameof(source)),
        };
    }

    /// <summary>An empty record of a snapshot of a source.</summary>
    /// <param name="source">The saved query or the dashboard.</param>
    /// <param name="trigger">Manual or scheduled.</param>
    /// <param name="takenBy">Who takes it.</param>
    /// <param name="day">The day.</param>
    /// <returns>The snapshot.</returns>
    public BiSnapshot Start(IBiShareable source, string trigger, Guid takenBy, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(source);
        var snapshot = new BiSnapshot
        {
            SourceType = source is BiDashboard ? BiVocabulary.DashboardResource : BiVocabulary.SavedQueryResource,
            SourceId = source.Id,
            Trigger = trigger,
            TakenBy = takenBy,
            TakenOn = day,
            Status = BiVocabulary.Ok,
        };
        snapshot.AssignTenant(tenants.TenantId);
        return snapshot;
    }

    private async Task<BiSnapshot> TakeQueryAsync(BiSavedQuery query, string trigger, Guid takenBy, DateOnly day, CancellationToken cancellationToken)
    {
        var snapshot = Start(query, trigger, takenBy, day);
        var scope = SnapshotScope.Of(companies);
        var outcome = await runner.RunAsync(SavedQueryContent.Read(query), cancellationToken).ConfigureAwait(false);
        snapshot.RowCount = outcome.Result.Rows.Count;
        snapshot.PayloadJson = JsonSerializer.Serialize(new { CompanyIds = scope, outcome.Result, outcome.Pivot }, SnapshotJson.Options);
        return snapshot;
    }

    private async Task<BiSnapshot> TakeDashboardAsync(BiDashboard dashboard, string trigger, Guid takenBy, DateOnly day, CancellationToken cancellationToken)
    {
        var snapshot = Start(dashboard, trigger, takenBy, day);
        var scope = SnapshotScope.Of(companies);
        var drawn = await figures.ReadAsync(dashboard, BiViewRequest.Empty, cancellationToken).ConfigureAwait(false);
        snapshot.RowCount = drawn.Sum(w => w.Data.Result?.Rows.Count ?? 0);
        var widgets = drawn.Select(w => new { w.Data.WidgetId, w.Widget.Title, w.Data.Status, w.Data.Error, w.Data.Result, w.Data.Pivot });
        snapshot.PayloadJson = JsonSerializer.Serialize(new { CompanyIds = scope, Widgets = widgets }, SnapshotJson.Options);
        if (drawn.Count > 0 && drawn.All(w => w.Data.Result is null))
        {
            snapshot.Status = BiVocabulary.Failed;
            snapshot.Error = drawn[0].Data.Error;
        }

        return snapshot;
    }
}

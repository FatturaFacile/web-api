// <copyright file="RefreshKpiSnapshotsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Analytics;

/// <summary>Stores one row per heavy indicator and day; an indicator that fails is skipped.</summary>
/// <param name="catalog">The indicators.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="clock">The clock.</param>
/// <param name="tenants">The company.</param>
public sealed class RefreshKpiSnapshotsCommandHandler(
    KpiCatalog catalog,
    IRepository<KpiSnapshot> snapshots,
    ITenantCalendar calendar,
    IDateTimeProvider clock,
    ITenantProvider tenants)
    : IRequestHandler<RefreshKpiSnapshotsCommand, int>
{
    /// <inheritdoc/>
    public Task<int> Handle(RefreshKpiSnapshotsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<int> HandleCoreAsync(RefreshKpiSnapshotsCommand request, CancellationToken cancellationToken)
    {
        var day = request.Day ?? (await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)).AddDays(-1);
        var period = new ReportPeriod(ReportPeriod.StartOfMonth(day), day);
        var stored = 0;
        foreach (var key in AnalyticsVocabulary.SnapshotKpis)
        {
            KpiFigure figure;
            try
            {
                figure = await catalog.Get(key).CalculateAsync(period, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is DomainException or InvalidOperationException or ArithmeticException)
            {
                continue;
            }

            var found = await snapshots.ListAsync(s => s.KpiKey == key && s.SnapshotDate == day, cancellationToken).ConfigureAwait(false);
            var snapshot = found.Count > 0 ? found[0] : new KpiSnapshot { KpiKey = key, SnapshotDate = day };
            snapshot.PeriodFrom = period.From;
            snapshot.PeriodTo = period.To;
            snapshot.Value = figure.Value;
            snapshot.DetailsJson = JsonSerializer.Serialize(figure.Details);
            snapshot.ComputedAt = clock.UtcNow;
            if (found.Count > 0)
            {
                snapshots.Update(snapshot);
            }
            else
            {
                snapshot.AssignTenant(tenants.TenantId);
                await snapshots.AddAsync(snapshot, cancellationToken).ConfigureAwait(false);
            }

            stored++;
        }

        return stored;
    }
}

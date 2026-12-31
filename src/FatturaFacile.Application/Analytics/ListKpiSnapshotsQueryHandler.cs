// <copyright file="ListKpiSnapshotsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Analytics;

/// <summary>Lists the stored values, oldest first, leaving out the indicators the caller cannot read.</summary>
/// <param name="catalog">The indicators.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class ListKpiSnapshotsQueryHandler(KpiCatalog catalog, IRepository<KpiSnapshot> snapshots, ITenantCalendar calendar)
    : IRequestHandler<ListKpiSnapshotsQuery, IReadOnlyList<KpiSnapshotDto>>
{
    private const int MaxRangeDays = 400;

    private const int DefaultRangeDays = 29;

    /// <inheritdoc/>
    public Task<IReadOnlyList<KpiSnapshotDto>> Handle(ListKpiSnapshotsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static KpiSnapshotDto Map(KpiSnapshot s) =>
        new(
            s.KpiKey,
            s.SnapshotDate,
            s.PeriodFrom,
            s.PeriodTo,
            s.Value,
            s.DetailsJson is null ? null : JsonSerializer.Deserialize<Dictionary<string, object?>>(s.DetailsJson),
            DateTime.SpecifyKind(s.ComputedAt, DateTimeKind.Utc));

    private async Task<IReadOnlyList<KpiSnapshotDto>> HandleCoreAsync(ListKpiSnapshotsQuery request, CancellationToken cancellationToken)
    {
        var to = ReportPeriod.Parse(request.To) ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var from = ReportPeriod.Parse(request.From) ?? to.AddDays(-DefaultRangeDays);
        if (to.DayNumber - from.DayNumber > MaxRangeDays)
        {
            throw AnalyticsErrors.SnapshotRangeTooLong();
        }

        var keys = request.Kpi is { } one ? new[] { one } : AnalyticsVocabulary.SnapshotKpis;
        var rows = new List<KpiSnapshotDto>();
        foreach (var key in keys)
        {
            if (!await catalog.CanReadAsync(catalog.Get(key), cancellationToken).ConfigureAwait(false))
            {
                if (request.Kpi is not null)
                {
                    throw AnalyticsErrors.IndicatorForbidden();
                }

                continue;
            }

            var found = await snapshots
                .ListAsync(s => s.KpiKey == key && s.SnapshotDate >= from && s.SnapshotDate <= to, cancellationToken)
                .ConfigureAwait(false);
            rows.AddRange(found.OrderBy(s => s.SnapshotDate).Take(MaxRangeDays).Select(Map));
        }

        return rows;
    }
}

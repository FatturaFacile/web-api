// <copyright file="GetPortfolioScurveQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>
/// Handles <see cref="GetPortfolioScurveQuery"/>: the cumulative PV, EV and AC at the end of each period, plus the two points
/// of the EAC projection from the last actual date to the planned end. A portfolio adds up the latest snapshot of each
/// project on or before each period end.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="snapshots">The snapshots.</param>
public sealed class GetPortfolioScurveQueryHandler(IRepository<PrjProject> projects, IRepository<PrjFinancialSnapshot> snapshots)
    : IRequestHandler<GetPortfolioScurveQuery, IReadOnlyDictionary<string, object?>>
{
    private const int MaxPeriods = 1000;

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(GetPortfolioScurveQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Text(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static DateOnly EndOfWeek(DateOnly day) => day.AddDays((7 - (int)day.DayOfWeek) % 7);

    private static DateOnly EndOfMonth(DateOnly day) => new(day.Year, day.Month, DateTime.DaysInMonth(day.Year, day.Month));

    private static List<DateOnly> PeriodEnds(DateOnly from, DateOnly to, string granularity)
    {
        var ends = new List<DateOnly>();
        var cursor = granularity switch
        {
            "day" => from,
            "week" => EndOfWeek(from),
            _ => EndOfMonth(from),
        };
        while (cursor < to && ends.Count < MaxPeriods)
        {
            ends.Add(cursor);
            cursor = granularity switch
            {
                "day" => cursor.AddDays(1),
                "week" => cursor.AddDays(7),
                _ => EndOfMonth(cursor.AddMonths(1)),
            };
        }

        ends.Add(to);
        return ends;
    }

    private async Task<IReadOnlyDictionary<string, object?>> HandleCoreAsync(GetPortfolioScurveQuery request, CancellationToken cancellationToken)
    {
        var granularity = string.IsNullOrEmpty(request.Granularity) ? "month" : request.Granularity;
        var wanted = request.ProjectIds.Select(Guid.Parse).ToHashSet();
        var found = await projects.ListAsync(p => wanted.Count == 0 || wanted.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        var ids = found.Select(p => p.Id).ToList();
        var series = (await snapshots.ListAsync(s => ids.Contains(s.ProjectId) && s.WbsNodeId == null, cancellationToken).ConfigureAwait(false))
            .GroupBy(s => s.ProjectId)
            .Select(g => g.OrderBy(s => s.SnapshotDate).ToList())
            .ToList();
        if (series.Count == 0)
        {
            return new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["granularity"] = granularity,
                ["currency"] = null,
                ["points"] = Array.Empty<object>(),
                ["forecast"] = Array.Empty<object>(),
            };
        }

        var dates = series.SelectMany(s => s).Select(s => s.SnapshotDate).ToList();
        var from = request.From is { Length: > 0 } start ? DateOnly.Parse(start, CultureInfo.InvariantCulture) : dates.Min();
        var to = request.To is { Length: > 0 } end ? DateOnly.Parse(end, CultureInfo.InvariantCulture) : dates.Max();
        var points = new List<Dictionary<string, object?>>();
        foreach (var day in PeriodEnds(from, to, granularity))
        {
            var latest = series.Select(s => s.FindLast(x => x.SnapshotDate <= day)).OfType<PrjFinancialSnapshot>().ToList();
            if (latest.Count > 0)
            {
                points.Add(new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["date"] = Text(day),
                    ["pv"] = SnapshotRows.Amount(latest.Sum(x => x.PlannedValue)),
                    ["ev"] = SnapshotRows.Amount(latest.Sum(x => x.EarnedValue)),
                    ["ac"] = SnapshotRows.Amount(latest.Sum(x => x.ActualCost)),
                });
            }
        }

        var lasts = series.ConvertAll(s => s[^1]);
        var latestDay = lasts.Max(s => s.SnapshotDate);
        var lastDate = latestDay > from ? latestDay : from;
        var plannedEnd = found.Select(p => p.PlannedEndDate).DefaultIfEmpty(lastDate).Max();
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["granularity"] = granularity,
            ["currency"] = series[0][0].CurrencyCode,
            ["budget_at_completion"] = SnapshotRows.Amount(lasts.Sum(s => s.BudgetAtCompletion)),
            ["points"] = points,
            ["forecast"] = new[]
            {
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["date"] = Text(lastDate), ["eac"] = SnapshotRows.Amount(lasts.Sum(s => s.ActualCost)) },
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["date"] = Text(plannedEnd > lastDate ? plannedEnd : lastDate), ["eac"] = SnapshotRows.Amount(lasts.Sum(s => s.EstimateAtCompletion)) },
            },
        };
    }
}

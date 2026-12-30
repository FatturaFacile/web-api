// <copyright file="HrKpiWidgetCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>
/// HR cockpit: turnover, absenteeism, overtime and billable utilisation. Only approved time and leave count; overtime
/// cost is compensation data and is masked without the grant.
/// </summary>
/// <param name="people">The employees, time and absences.</param>
public sealed class HrKpiWidgetCalculator(KpiPeopleData people) : IKpiWidgetCalculator
{
    private const decimal HoursPerDay = 8m;
    private const int UtilizationTarget = 75;
    private const int TeamRows = 10;

    /// <inheritdoc/>
    public IReadOnlyList<string> Supports { get; } =
        [KpiCodes.HeadcountTurnover, KpiCodes.Absenteeism, KpiCodes.OvertimeTrend, KpiCodes.BillableUtilization];

    /// <inheritdoc/>
    public Task<decimal?> HeadlineAsync(string code, KpiFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return HeadlineAsyncCoreAsync(code, filter, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<KpiDataDictionary> PayloadAsync(string code, KpiWidgetContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return PayloadAsyncCoreAsync(code, context, cancellationToken);
    }

    private static decimal? Utilization(IReadOnlyCollection<KpiTime> rows) => KpiMath.Percent(rows.Sum(t => t.Billable), rows.Sum(t => t.Total));

    private static int WorkingDays(DateOnly from, DateOnly to) =>
        Enumerable.Range(0, to.DayNumber - from.DayNumber + 1).Count(i => from.AddDays(i).DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday));

    private static KpiDataDictionary UtilizationPayload(IReadOnlyCollection<KpiTime> rows) => new()
    {
        ["unit"] = "percent",
        ["target"] = UtilizationTarget,
        ["rate"] = Utilization(rows),
        ["billable_hours"] = KpiMath.Round(rows.Sum(t => t.Billable)),
        ["total_hours"] = KpiMath.Round(rows.Sum(t => t.Total)),
        ["teams"] = rows
            .GroupBy(t => t.TeamId)
            .Select(g => (TeamId: g.Key, Rate: Utilization([.. g]), Billable: g.Sum(t => t.Billable), Total: g.Sum(t => t.Total)))
            .OrderByDescending(t => t.Rate ?? -1m)
            .Take(TeamRows)
            .Select(t => new KpiDataDictionary
            {
                ["team_id"] = t.TeamId,
                ["rate"] = t.Rate,
                ["billable_hours"] = KpiMath.Round(t.Billable),
                ["total_hours"] = KpiMath.Round(t.Total),
            })
            .ToList(),
    };

    private async Task<List<KpiPerson>> ScopedPeopleAsync(KpiFilter filter, CancellationToken cancellationToken) =>
    [
        .. (await people.PeopleAsync(cancellationToken).ConfigureAwait(false))
            .Where(p => filter.IncludesCompany(p.CompanyId) && filter.IncludesCostCenter(p.CostCenterId)),
    ];

    private async Task<List<KpiTime>> TimeAsync(KpiFilter filter, CancellationToken cancellationToken) =>
    [
        .. (await people.TimeAsync(cancellationToken).ConfigureAwait(false))
            .Where(t => t.Date >= filter.From && t.Date <= filter.To && filter.IncludesCompany(t.CompanyId) && filter.IncludesCostCenter(t.CostCenterId)),
    ];

    private async Task<(decimal? Rate, int Leavers, int Opening, int Closing)> TurnoverAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        // Leavers of the period over the average of the opening and closing headcount.
        var scoped = await ScopedPeopleAsync(filter, cancellationToken).ConfigureAwait(false);
        var opening = scoped.Count(p => p.EmployedOn(filter.From.AddDays(-1)));
        var closing = scoped.Count(p => p.EmployedOn(filter.To));
        var leavers = scoped.Count(p => p.TerminationDate >= filter.From && p.TerminationDate <= filter.To);
        return (KpiMath.Percent(leavers, (opening + closing) / 2m), leavers, opening, closing);
    }

    private async Task<KpiDataDictionary> TurnoverPayloadAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        var (rate, leavers, opening, closing) = await TurnoverAsync(filter, cancellationToken).ConfigureAwait(false);
        return new KpiDataDictionary
        {
            ["unit"] = "percent",
            ["rate"] = rate,
            ["leavers"] = leavers,
            ["opening_headcount"] = opening,
            ["closing_headcount"] = closing,
        };
    }

    private async Task<List<KpiAbsence>> AbsencesAsync(KpiFilter filter, DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
    [
        .. (await people.AbsencesAsync(cancellationToken).ConfigureAwait(false))
            .Where(a => a.Start >= from && a.Start <= to && filter.IncludesCompany(a.CompanyId)),
    ];

    private async Task<(decimal? Rate, decimal Absent, decimal Planned)> AbsenteeismAsync(KpiFilter filter, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        // Approved sick and accident hours over the contractual hours of the period (FTE x 8h x working days).
        var hours = (await AbsencesAsync(filter, from, to, cancellationToken).ConfigureAwait(false)).Sum(a => a.Hours);
        var fte = (await ScopedPeopleAsync(filter, cancellationToken).ConfigureAwait(false)).Where(p => p.EmployedOn(to)).Sum(p => p.FteRatio);
        var planned = fte * HoursPerDay * WorkingDays(from, to);
        return (KpiMath.Percent(hours, planned), KpiMath.Round(hours), KpiMath.Round(planned));
    }

    private async Task<KpiDataDictionary> AbsenteeismPayloadAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        List<KpiDataDictionary> series = [];
        foreach (var month in KpiMath.Months(filter.From, filter.To))
        {
            var start = month < filter.From ? filter.From : month;
            var end = month.AddMonths(1).AddDays(-1);
            end = end > filter.To ? filter.To : end;
            var (monthly, _, _) = await AbsenteeismAsync(filter, start, end, cancellationToken).ConfigureAwait(false);
            series.Add(new KpiDataDictionary { ["period"] = KpiMath.Month(month), ["rate"] = monthly });
        }

        var (rate, absent, planned) = await AbsenteeismAsync(filter, filter.From, filter.To, cancellationToken).ConfigureAwait(false);
        var heatmap = (await AbsencesAsync(filter, filter.From, filter.To, cancellationToken).ConfigureAwait(false))
            .GroupBy(a => (a.DepartmentId, Period: KpiMath.Month(a.Start)))
            .OrderBy(g => g.Key.Period, StringComparer.Ordinal)
            .ThenBy(g => g.Key.DepartmentId)
            .Select(g => new KpiDataDictionary
            {
                ["department_id"] = g.Key.DepartmentId,
                ["period"] = g.Key.Period,
                ["hours"] = KpiMath.Round(g.Sum(a => a.Hours)),
            })
            .ToList();
        return new KpiDataDictionary
        {
            ["unit"] = "percent",
            ["rate"] = rate,
            ["absence_hours"] = absent,
            ["planned_hours"] = planned,
            ["series"] = series,
            ["heatmap"] = heatmap,
        };
    }

    private async Task<KpiDataDictionary> OvertimePayloadAsync(KpiWidgetContext context, CancellationToken cancellationToken)
    {
        var sees = context.Access.SeesCompensation;
        var rows = await TimeAsync(context.Filter, cancellationToken).ConfigureAwait(false);
        decimal? Cost(IEnumerable<KpiTime> items) => sees ? context.Money(items.Sum(t => t.Overtime * t.HourlyCost)) : null;
        return new KpiDataDictionary
        {
            ["unit"] = "hours",
            ["masked"] = !sees,
            ["hours"] = KpiMath.Round(rows.Sum(t => t.Overtime)),
            ["cost"] = Cost(rows),
            ["series"] = rows
                .GroupBy(t => KpiMath.Month(t.Date), StringComparer.Ordinal)
                .OrderBy(g => g.Key, StringComparer.Ordinal)
                .Select(g => new KpiDataDictionary { ["period"] = g.Key, ["hours"] = KpiMath.Round(g.Sum(t => t.Overtime)), ["cost"] = Cost(g) })
                .ToList(),
        };
    }

    private async Task<decimal?> HeadlineAsyncCoreAsync(string code, KpiFilter filter, CancellationToken cancellationToken) => code switch
    {
        KpiCodes.HeadcountTurnover => (await TurnoverAsync(filter, cancellationToken).ConfigureAwait(false)).Rate,
        KpiCodes.Absenteeism => (await AbsenteeismAsync(filter, filter.From, filter.To, cancellationToken).ConfigureAwait(false)).Rate,
        KpiCodes.OvertimeTrend => KpiMath.Round((await TimeAsync(filter, cancellationToken).ConfigureAwait(false)).Sum(t => t.Overtime)),
        KpiCodes.BillableUtilization => Utilization(await TimeAsync(filter, cancellationToken).ConfigureAwait(false)),
        _ => null,
    };

    private async Task<KpiDataDictionary> PayloadAsyncCoreAsync(string code, KpiWidgetContext context, CancellationToken cancellationToken)
    {
        return code switch
        {
            KpiCodes.HeadcountTurnover => await TurnoverPayloadAsync(context.Filter, cancellationToken).ConfigureAwait(false),
            KpiCodes.Absenteeism => await AbsenteeismPayloadAsync(context.Filter, cancellationToken).ConfigureAwait(false),
            KpiCodes.OvertimeTrend => await OvertimePayloadAsync(context, cancellationToken).ConfigureAwait(false),
            KpiCodes.BillableUtilization => UtilizationPayload(await TimeAsync(context.Filter, cancellationToken).ConfigureAwait(false)),
            _ => [],
        };
    }
}

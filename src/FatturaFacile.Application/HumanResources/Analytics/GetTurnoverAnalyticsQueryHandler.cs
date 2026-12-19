// <copyright file="GetTurnoverAnalyticsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>Handles <see cref="GetTurnoverAnalyticsQuery"/>.</summary>
/// <param name="roster">The people and the departments.</param>
/// <param name="interviews">The exit interviews.</param>
/// <param name="clock">The clock.</param>
public sealed class GetTurnoverAnalyticsQueryHandler(HrAnalyticsRoster roster, IRepository<ExitInterview> interviews, TimeProvider clock)
    : IRequestHandler<GetTurnoverAnalyticsQuery, TurnoverAnalyticsDto>
{
    /// <inheritdoc/>
    public Task<TurnoverAnalyticsDto> Handle(GetTurnoverAnalyticsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Filter, cancellationToken);
    }

    private static TurnoverFiguresDto Figures(IReadOnlyList<Employee> employees, string label, DateOnly start, DateOnly end)
    {
        var opening = employees.Count(x => HrAnalyticsCalendar.IsEmployedOn(x, start.AddDays(-1)));
        var closing = employees.Count(x => HrAnalyticsCalendar.IsEmployedOn(x, end));
        var terminations = employees.Count(x => x.TerminationDate is { } left && left >= start && left <= end);
        var average = (opening + closing) / 2m;
        return new TurnoverFiguresDto
        {
            Period = label,
            Start = start,
            End = end,
            OpeningHeadcount = opening,
            ClosingHeadcount = closing,
            Hires = employees.Count(x => x.HireDate >= start && x.HireDate <= end),
            Terminations = terminations,
            AverageHeadcount = HrAnalyticsCalendar.Round(average),
            TurnoverRate = HrAnalyticsCalendar.Rate(terminations, average),
        };
    }

    private async Task<TurnoverAnalyticsDto> HandleCoreAsync(HrAnalyticsFilter filter, CancellationToken cancellationToken)
    {
        var (from, to) = HrAnalyticsCalendar.RangeOf(filter, HrAnalyticsCalendar.Today(clock));
        var granularity = filter.Granularity ?? HrAnalyticsGranularities.Month;
        var employees = await roster.EmployeesAsync(cancellationToken).ConfigureAwait(false);
        var periods = HrAnalyticsCalendar.Periods(from, to, granularity).Select(x => Figures(employees, x.Label, x.Start, x.End)).ToList();
        var leavers = employees.Where(x => x.TerminationDate is { } left && left >= from && left <= to).Select(x => x.Id).ToList();
        var reasons = leavers.Count == 0
            ? []
            : (await interviews.ListAsync(x => leavers.Contains(x.EmployeeId), cancellationToken).ConfigureAwait(false))
                .GroupBy(x => x.ReasonCode, StringComparer.Ordinal)
                .Select(x => new TurnoverReasonDto { ReasonCode = x.Key, Count = x.Count() })
                .OrderByDescending(x => x.Count).ThenBy(x => x.ReasonCode, StringComparer.Ordinal)
                .ToList();
        return new TurnoverAnalyticsDto
        {
            From = from,
            To = to,
            Granularity = granularity,
            Periods = periods,
            Totals = Figures(employees, "total", from, to),
            ByReason = reasons,
            LeaversWithoutExitInterview = Math.Max(0, leavers.Count - reasons.Sum(x => x.Count)),
        };
    }
}

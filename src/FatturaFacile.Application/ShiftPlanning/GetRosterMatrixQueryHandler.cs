// <copyright file="GetRosterMatrixQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>
/// Handles <see cref="GetRosterMatrixQuery"/>: the scheduler grid with rows per employee (scheduled against contractual hours) or per
/// role, the open shifts, the daily coverage (an open shift is a gap in the coverage of its template and day) and the labour cost.
/// </summary>
/// <param name="periods">The roster periods.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="directory">The employee directory.</param>
public sealed class GetRosterMatrixQueryHandler(
    IRepository<RosterSchedulePeriod> periods,
    IRepository<RosterShiftAssignment> assignments,
    RosterPresenter presenter,
    RosterEmployeeDirectory directory)
    : IRequestHandler<GetRosterMatrixQuery, RosterMatrixDto>
{
    private const string DayFormat = "yyyy-MM-dd";
    private const string NoRole = "none";

    /// <inheritdoc/>
    public Task<RosterMatrixDto> Handle(GetRosterMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string DayKey(DateOnly date) => date.ToString(DayFormat, CultureInfo.InvariantCulture);

    private static decimal Cost(IEnumerable<Line> lines) => Math.Round(lines.Sum(l => l.Shift.EstimatedLaborCost), 2, MidpointRounding.AwayFromZero);

    private static int Worked(IEnumerable<Line> lines) => lines.Where(l => !l.View.IsOpen).Sum(l => l.Minutes);

    private static Dictionary<string, IReadOnlyList<RosterAssignmentDto>> Cells(IEnumerable<Line> lines, IReadOnlyDictionary<Guid, string>? names)
    {
        var cells = new Dictionary<string, IReadOnlyList<RosterAssignmentDto>>(StringComparer.Ordinal);
        foreach (var group in lines.GroupBy(l => l.Shift.ShiftDate))
        {
            cells[DayKey(group.Key)] = [.. group.Select(l => Named(l, names))];
        }

        return cells;
    }

    private static RosterAssignmentDto Named(Line line, IReadOnlyDictionary<Guid, string>? names)
    {
        if (names is null)
        {
            return line.View;
        }

        var name = line.Shift.EmployeeId is { } id ? names.GetValueOrDefault(id) : null;
        return line.View with { EmployeeName = name };
    }

    private static List<RosterCoverageCellDto> Coverage(IReadOnlyList<Line> lines)
    {
        var cells = new List<RosterCoverageCellDto>();
        foreach (var group in lines.GroupBy(l => (l.Shift.ShiftDate, l.Shift.ShiftTemplateId)))
        {
            var open = group.Count(l => l.View.IsOpen);
            var total = group.Count();
            var ratio = Math.Round((decimal)(total - open) / total, 2, MidpointRounding.AwayFromZero);
            cells.Add(new RosterCoverageCellDto
            {
                Date = group.Key.ShiftDate,
                ShiftTemplateId = group.Key.ShiftTemplateId,
                Assigned = total - open,
                Open = open,
                CoverageRatio = ratio,
                Level = LevelOf(open, ratio),
            });
        }

        return cells;
    }

    private static List<DateOnly> Days(DateOnly start, int count)
    {
        var days = new List<DateOnly>(count);
        for (var offset = 0; offset < count; offset++)
        {
            days.Add(start.AddDays(offset));
        }

        return days;
    }

    private static string LevelOf(int open, decimal ratio)
    {
        return (open, ratio) switch
        {
            (0, _) => "ok",
            (_, < 0.5m) => "critical",
            _ => "low",
        };
    }

    private static RosterMatrixTotalsDto Totals(IReadOnlyList<Line> lines)
    {
        var byDay = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var line in lines)
        {
            var day = DayKey(line.Shift.ShiftDate);
            byDay[day] = byDay.GetValueOrDefault(day) + line.Shift.EstimatedLaborCost;
        }

        var issues = lines.SelectMany(l => l.View.ComplianceWarnings).ToList();
        return new RosterMatrixTotalsDto
        {
            LaborCost = Cost(lines),
            LaborCostByDay = byDay.ToDictionary(p => p.Key, p => Math.Round(p.Value, 2, MidpointRounding.AwayFromZero), StringComparer.Ordinal),
            ScheduledMinutes = Worked(lines),
            OpenShifts = lines.Count(l => l.View.IsOpen),
            BlockingIssues = issues.Count(i => i.IsBlocking),
            Warnings = issues.Count(i => !i.IsBlocking),
        };
    }

    private static List<RosterMatrixRowDto> RoleRows(IReadOnlyList<Line> lines, IReadOnlyDictionary<Guid, string> names)
    {
        var rows = new List<RosterMatrixRowDto>();
        foreach (var group in lines.GroupBy(l => l.Shift.RequiredRoleOrSkillId))
        {
            rows.Add(new RosterMatrixRowDto
            {
                Key = group.Key is { } role ? role.ToString() : NoRole,
                RoleOrSkillId = group.Key,
                ScheduledMinutes = Worked(group),
                LaborCost = Cost(group),
                Cells = Cells(group, names),
            });
        }

        return rows;
    }

    private static List<RosterMatrixRowDto> EmployeeRows(IReadOnlyList<Line> lines, IReadOnlyDictionary<Guid, string> names, IReadOnlyDictionary<Guid, RosterEmployeeProfile> profiles, int days)
    {
        var rows = new List<RosterMatrixRowDto>();
        foreach (var group in lines.Where(l => !l.View.IsOpen).GroupBy(l => l.Shift.EmployeeId!.Value))
        {
            var scheduled = Worked(group);
            var contractual = profiles.TryGetValue(group.Key, out var profile) ? (int)Math.Round(profile.WeeklyHours * 60m / 7m * days, MidpointRounding.AwayFromZero) : 0;
            rows.Add(new RosterMatrixRowDto
            {
                Key = group.Key.ToString(),
                EmployeeId = group.Key,
                EmployeeName = names.GetValueOrDefault(group.Key),
                ContractMinutes = contractual,
                ScheduledMinutes = scheduled,
                UtilisationPercent = contractual > 0 ? Math.Round((decimal)scheduled / contractual * 100m, 1, MidpointRounding.AwayFromZero) : null,
                LaborCost = Cost(group),
                Cells = Cells(group, names: null),
            });
        }

        return [.. rows.OrderBy(r => r.EmployeeName, StringComparer.Ordinal).ThenBy(r => r.Key, StringComparer.Ordinal)];
    }

    private async Task<RosterMatrixDto> HandleCoreAsync(GetRosterMatrixQuery request, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(request.PeriodId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.PeriodNotFound();
        var shifts = (await assignments.ListAsync(x => x.RosterSchedulePeriodId == period.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.StartAt)
            .ThenBy(x => x.Id)
            .ToList();
        var kinds = await presenter.TemplatesAsync(shifts.Select(x => x.ShiftTemplateId), cancellationToken).ConfigureAwait(false);
        var lines = shifts.ConvertAll(s => new Line(s, RosterPresenter.ViewOf(s, kinds.GetValueOrDefault(s.ShiftTemplateId), includeCost: true), RosterJson.ReadSurcharges(s.SurchargeBreakdownJson).WorkedMinutes));
        var employeeIds = shifts.Where(s => s.EmployeeId is not null).Select(s => s.EmployeeId!.Value).Distinct().ToList();
        var names = await directory.NamesAsync(employeeIds, cancellationToken).ConfigureAwait(false);
        var byRole = string.Equals(request.GroupBy, GetRosterMatrixQuery.ByRole, StringComparison.Ordinal);
        var days = period.EndDate.DayNumber - period.StartDate.DayNumber + 1;
        List<RosterMatrixRowDto> rows;
        if (byRole)
        {
            rows = RoleRows(lines, names);
        }
        else
        {
            var profiles = await directory.ProfilesForAsync(employeeIds, period.StartDate, cancellationToken).ConfigureAwait(false);
            rows = EmployeeRows(lines, names, profiles, days);
        }

        return new RosterMatrixDto
        {
            Period = RosterViews.PeriodOf(period),
            Days = Days(period.StartDate, days),
            GroupBy = byRole ? GetRosterMatrixQuery.ByRole : GetRosterMatrixQuery.ByEmployee,
            Rows = rows,
            OpenShifts = [.. lines.Where(l => l.View.IsOpen).Select(l => l.View)],
            Coverage = Coverage(lines),
            Totals = Totals(lines),
        };
    }

    private sealed record Line(RosterShiftAssignment Shift, RosterAssignmentDto View, int Minutes);
}

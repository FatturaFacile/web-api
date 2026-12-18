// <copyright file="MatrixReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Builds the weekly grid.</summary>
/// <param name="sheets">The weeks.</param>
/// <param name="entries">The time entries.</param>
/// <param name="projects">The projects.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="attendance">The attendance comparison.</param>
/// <param name="mapper">The mapper.</param>
public sealed class MatrixReader(
    WeeklyTimesheets sheets,
    IRepository<PrjTimeEntry> entries,
    IRepository<PrjProject> projects,
    IRepository<PrjWbsNode> nodes,
    AttendanceReconciliation attendance,
    IMapper mapper)
{
    /// <summary>Reads the grid of a person.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="week">The week.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The grid.</returns>
    public async Task<MatrixDto> ReadAsync(Guid userId, IsoWeek week, CancellationToken cancellationToken)
    {
        var (start, end) = (week.Start, week.End);
        var period = await sheets.FindAsync(userId, week, cancellationToken).ConfigureAwait(false);
        var editable = period is null || PrjTimesheetVocabulary.IsEditable(period.Status);
        var found = await entries.ListAsync(e => e.UserId == userId && e.WorkDate >= start && e.WorkDate <= end, cancellationToken).ConfigureAwait(false);
        var projectIds = found.Select(e => e.ProjectId).Distinct().ToList();
        var names = (await projects.ListAsync(p => projectIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var nodeIds = found.Where(e => e.WbsNodeId != null).Select(e => e.WbsNodeId!.Value).Distinct().ToList();
        var titles = (await nodes.ListAsync(n => nodeIds.Contains(n.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(n => n.Id, n => n.Title);

        var rows = found.GroupBy(TimesheetRowKey.Of).Select(row =>
        {
            var project = names.GetValueOrDefault(row.Key.ProjectId);
            return new MatrixRowDto
            {
                Key = row.Key.ToString(),
                ProjectId = row.Key.ProjectId,
                ProjectName = project?.Name,
                ProjectNumber = project?.ProjectNumber,
                WbsNodeId = row.Key.WbsNodeId,
                WbsName = row.Key.WbsNodeId is { } nodeId ? titles.GetValueOrDefault(nodeId) : null,
                ActivityTypeCode = row.Key.ActivityTypeCode,
                IsBillable = row.Key.IsBillable,
                TotalHours = row.Sum(e => e.HoursWorked),
                Cells = row.GroupBy(e => Text(e.WorkDate), StringComparer.Ordinal).ToDictionary(g => g.Key, g => Cell([.. g], editable), StringComparer.Ordinal),
            };
        }).OrderBy(r => r.ProjectNumber, StringComparer.Ordinal).ThenBy(r => r.Key, StringComparer.Ordinal).ToList();

        var total = found.Sum(e => e.HoursWorked);
        var billable = found.Where(e => e.IsBillable).Sum(e => e.HoursWorked);
        var holidays = await attendance.HolidaysAsync(week.Dates(), cancellationToken).ConfigureAwait(false);
        var head = period is null
            ? new TimesheetPeriodDto { EmployeeId = userId, WeekIso = week.ToString(), StartDate = start, EndDate = end, Status = PrjTimesheetVocabulary.Draft, IsEditable = true }
            : mapper.Map<TimesheetPeriodDto>(period);

        return new MatrixDto
        {
            Period = head with { TotalLoggedHours = total, BillableHours = billable, NonBillableHours = total - billable },
            Days = week.Dates().Select((date, index) => new MatrixDayDto { Date = date, Weekday = index + 1, IsHoliday = holidays.Contains(date) }).ToList(),
            Rows = rows,
            Totals = new MatrixTotalsDto
            {
                Daily = week.Dates().ToDictionary(Text, date => found.Where(e => e.WorkDate == date).Sum(e => e.HoursWorked), StringComparer.Ordinal),
                Total = total,
                Billable = billable,
                NonBillable = total - billable,
                UtilizationPct = CostFigures.Percent(billable, total) ?? 0m,
            },
            Attendance = await attendance.ForWeekAsync(userId, week, cancellationToken).ConfigureAwait(false),
        };
    }

    private static string Text(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static MatrixCellDto Cell(IReadOnlyList<PrjTimeEntry> found, bool weekEditable)
    {
        // The editable entry, if any, stands for the cell; the hours are those of all its entries.
        var entry = found.OrderByDescending(e => PrjTimesheetVocabulary.IsEditable(e.Status)).First();
        return new()
        {
            EntryId = entry.Id,
            Hours = found.Sum(e => e.HoursWorked),
            Description = entry.WorkSummary,
            ApprovalStatus = entry.ApprovalStatus,
            BillingStatus = entry.BillingStatus,
            InternalCostRate = entry.CostRate,
            ExternalBillingRate = entry.ChargeRate,
            IsEditable = weekEditable && PrjTimesheetVocabulary.IsEditable(entry.Status),
        };
    }
}

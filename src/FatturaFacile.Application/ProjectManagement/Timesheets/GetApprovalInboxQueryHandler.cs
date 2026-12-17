// <copyright file="GetApprovalInboxQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="GetApprovalInboxQuery"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="rights">The rights.</param>
/// <param name="entries">The entries.</param>
/// <param name="periods">The periods.</param>
/// <param name="projects">The projects.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="staff">The staff.</param>
[SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "Query predicates translated to SQL.")]
public sealed class GetApprovalInboxQueryHandler(TimesheetAccess access, PrjAccess rights, IRepository<PrjTimeEntry> entries, IRepository<PrjTimesheetPeriod> periods, IRepository<PrjProject> projects, IRepository<PrjWbsNode> nodes, TimesheetStaff staff)
    : IRequestHandler<GetApprovalInboxQuery, ApprovalInboxDto>
{
    /// <inheritdoc/>
    public Task<ApprovalInboxDto> Handle(GetApprovalInboxQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ApprovalInboxDto> HandleCoreAsync(GetApprovalInboxQuery request, CancellationToken cancellationToken)
    {

        var me = access.Me();
        var manager = await rights.IsManagerAsync(cancellationToken).ConfigureAwait(false);
        var ownWork = await rights.CanApproveOwnWorkAsync(cancellationToken).ConfigureAwait(false);

        var waiting = new List<PrjTimeEntry>();
        var owners = new Dictionary<Guid, PrjProject>();
        if (!string.Equals(request.Scope, "line_manager", StringComparison.Ordinal))
        {
            var submitted = await entries
                .ListAsync(
                    e => e.TimesheetPeriodId != null && e.Status == PrjTimesheetVocabulary.EntrySubmitted
                        && e.ApprovalStatus == PrjTimesheetVocabulary.Pending && (ownWork || e.UserId != me),
                    cancellationToken)
                .ConfigureAwait(false);
            var projectIds = submitted.Select(e => e.ProjectId).Distinct().ToList();
            owners = (await projects.ListAsync(p => projectIds.Contains(p.Id) && (manager || p.ProjectManagerUserId == me), cancellationToken).ConfigureAwait(false))
                .ToDictionary(p => p.Id);
            waiting = [.. submitted.Where(e => owners.ContainsKey(e.ProjectId)).OrderBy(e => e.WorkDate)];
        }

        IReadOnlyList<PrjTimesheetPeriod> weeks = [];
        if (!string.Equals(request.Scope, "pm", StringComparison.Ordinal))
        {
            weeks = await periods
                .ListAsync(
                    p => p.Status == PrjTimesheetVocabulary.Submitted && p.LineManagerApprovedAt == null
                        && (manager || p.LineManagerId == me) && (ownWork || p.EmployeeUserId != me),
                    cancellationToken)
                .ConfigureAwait(false);
        }

        var weekIds = weeks.Select(p => (Guid?)p.Id).ToList();
        var open = (await entries.ListAsync(e => weekIds.Contains(e.TimesheetPeriodId) && e.ApprovalStatus != PrjTimesheetVocabulary.Approved, cancellationToken).ConfigureAwait(false))
            .ToLookup(e => e.TimesheetPeriodId);
        var names = await staff.NamesAsync(waiting.Select(e => e.UserId).Concat(weeks.Select(p => p.EmployeeUserId)), cancellationToken).ConfigureAwait(false);
        var nodeIds = waiting.Where(e => e.WbsNodeId != null).Select(e => e.WbsNodeId!.Value).Distinct().ToList();
        var titles = (await nodes.ListAsync(n => nodeIds.Contains(n.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(n => n.Id, n => n.Title);

        var rows = waiting.ConvertAll(e =>
        {
            var revenue = e.IsBillable ? e.TotalCharge : 0m;
            return new InboxEntryDto
            {
                EntryId = e.Id,
                PeriodId = e.TimesheetPeriodId!.Value,
                ProjectId = e.ProjectId,
                ProjectName = owners[e.ProjectId].Name,
                WbsName = e.WbsNodeId is { } nodeId ? titles.GetValueOrDefault(nodeId) : null,
                EmployeeId = e.UserId,
                EmployeeName = names.GetValueOrDefault(e.UserId),
                WorkDate = e.WorkDate,
                Hours = e.HoursWorked,
                IsBillable = e.IsBillable,
                Description = e.WorkSummary,
                Revenue = revenue,
                Cost = e.TotalCost,
                Margin = revenue - e.TotalCost,
            };
        });

        return new ApprovalInboxDto
        {
            Pm = new ProjectManagerQueueDto
            {
                Entries = rows,
                Summary = new MarginSummaryDto { Revenue = rows.Sum(r => r.Revenue), Cost = rows.Sum(r => r.Cost), Margin = rows.Sum(r => r.Margin) },
            },
            LineManager = new LineManagerQueueDto
            {
                Periods = weeks.OrderBy(p => p.WeekIso, StringComparer.Ordinal).Select(p => new InboxPeriodDto
                {
                    Id = p.Id,
                    EmployeeId = p.EmployeeUserId,
                    EmployeeName = names.GetValueOrDefault(p.EmployeeUserId),
                    WeekIso = p.WeekIso,
                    TotalLoggedHours = p.TotalLoggedHours,
                    BillableHours = p.BillableHours,
                    NonBillableHours = p.NonBillableHours,
                    Status = p.Status,
                    AttendanceStatus = p.AttendanceStatus,
                    AttendanceDelta = p.AttendanceDeltaHours,
                    DiscrepancyNote = p.DiscrepancyNote,
                    PendingPmEntries = open[p.Id].Count(),
                }).ToList(),
            },
        };
    }
}

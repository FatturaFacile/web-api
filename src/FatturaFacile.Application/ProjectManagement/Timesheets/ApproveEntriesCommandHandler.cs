// <copyright file="ApproveEntriesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="ApproveEntriesCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="entries">The entries.</param>
/// <param name="projects">The projects.</param>
/// <param name="sheets">The sheets.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="journal">The journal.</param>
/// <param name="clock">The clock.</param>
public sealed class ApproveEntriesCommandHandler(TimesheetAccess access, IRepository<PrjTimeEntry> entries, IRepository<PrjProject> projects, WeeklyTimesheets sheets, TimesheetDecisions decisions, PrjJournal journal, TimeProvider clock)
    : IRequestHandler<ApproveEntriesCommand, ApprovedCountDto>
{
    /// <inheritdoc/>
    public Task<ApprovedCountDto> Handle(ApproveEntriesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ApprovedCountDto> HandleCoreAsync(ApproveEntriesCommand request, CancellationToken cancellationToken)
    {

        var ids = request.EntryIds.ToList();
        var found = await entries.ListAsync(e => ids.Contains(e.Id) && e.TimesheetPeriodId != null, cancellationToken).ConfigureAwait(false);
        if (request.ByRoute && found.Count == 0)
        {
            throw TimesheetErrors.EntryNotFound();
        }

        var owners = new Dictionary<Guid, PrjProject>();
        foreach (var entry in found)
        {
            if (!owners.TryGetValue(entry.ProjectId, out var project))
            {
                project = await projects.GetByIdAsync(entry.ProjectId, cancellationToken).ConfigureAwait(false) ?? throw PrjErrors.ProjectNotFound();
                owners[entry.ProjectId] = project;
            }

            await access.EnsureCanDecideEntryAsync(project, entry, cancellationToken).ConfigureAwait(false);
        }

        var submitted = found.Where(e => string.Equals(e.Status, PrjTimesheetVocabulary.EntrySubmitted, StringComparison.Ordinal)).ToList();
        if (request.ByRoute && submitted.Count == 0)
        {
            throw TimesheetErrors.ApproveEntryOnlySubmitted(found[0].Status);
        }

        foreach (var entry in submitted)
        {
            entry.ApprovalStatus = PrjTimesheetVocabulary.Approved;
            entry.PmApprovedBy = access.Me();
            entry.PmApprovedAt = clock.GetUtcNow().UtcDateTime;
            entry.PmRejectionReason = null;
            entries.Update(entry);
            var hours = entry.HoursWorked.ToString(CultureInfo.InvariantCulture);
            await journal.RecordAsync(owners[entry.ProjectId], "timesheet_pm_approved", $"Project manager approved {hours}h", before: null, after: null, cancellationToken).ConfigureAwait(false);
        }

        foreach (var periodId in submitted.Select(e => e.TimesheetPeriodId!.Value).Distinct())
        {
            var period = await sheets.RequireAsync(periodId, cancellationToken).ConfigureAwait(false);
            await decisions.FinalizeAsync(period, cancellationToken).ConfigureAwait(false);
        }

        return new ApprovedCountDto { Approved = submitted.Count };
    }
}

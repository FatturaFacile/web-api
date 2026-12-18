// <copyright file="RejectTimeEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="RejectTimeEntryCommand"/>.</summary>
/// <param name="book">The shared rules.</param>
/// <param name="people">The person rules.</param>
/// <param name="entries">The time entries.</param>
/// <param name="journal">The project journal.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class RejectTimeEntryCommandHandler(TimeEntryBook book, TimesheetAccess people, IRepository<PrjTimeEntry> entries, PrjJournal journal, IUnitOfWork unitOfWork, IMapper mapper, TimeProvider clock)
    : IRequestHandler<RejectTimeEntryCommand, TimeEntryDto>
{
    /// <inheritdoc/>
    public Task<TimeEntryDto> Handle(RejectTimeEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeEntryDto> HandleCoreAsync(RejectTimeEntryCommand request, CancellationToken cancellationToken)
    {
        var entry = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var project = await book.ProjectAsync(entry.ProjectId, cancellationToken).ConfigureAwait(false);
        await people.EnsureCanDecideEntryAsync(project, entry, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(entry.Status, PrjTimesheetVocabulary.EntrySubmitted, StringComparison.Ordinal))
        {
            throw TimesheetErrors.RejectEntryOnlySubmitted(entry.Status);
        }

        if (entry.TimesheetPeriodId is not null)
        {
            throw TimesheetErrors.EntryInWeek();
        }

        entry.Status = PrjTimesheetVocabulary.EntryRejected;
        entry.ApprovalStatus = PrjTimesheetVocabulary.Rejected;
        entry.RejectedBy = people.Me();
        entry.RejectedAt = clock.GetUtcNow().UtcDateTime;
        entry.RejectionReason = request.Reason.Value;
        entries.Update(entry);
        await journal.RecordAsync(project, "timesheet_rejected", $"Rejected hours: {request.Reason.Value}", before: null, after: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimeEntryDto>(entry);
    }
}

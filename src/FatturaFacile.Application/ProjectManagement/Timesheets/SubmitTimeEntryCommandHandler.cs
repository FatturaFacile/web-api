// <copyright file="SubmitTimeEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="SubmitTimeEntryCommand"/>.</summary>
/// <param name="book">The shared rules.</param>
/// <param name="entries">The time entries.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class SubmitTimeEntryCommandHandler(TimeEntryBook book, IRepository<PrjTimeEntry> entries, IMapper mapper, TimeProvider clock)
    : IRequestHandler<SubmitTimeEntryCommand, TimeEntryDto>
{
    /// <inheritdoc/>
    public Task<TimeEntryDto> Handle(SubmitTimeEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeEntryDto> HandleCoreAsync(SubmitTimeEntryCommand request, CancellationToken cancellationToken)
    {
        var entry = await book.EditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var week = entry.TimesheetPeriodId;

        // Submitted on its own: the entry leaves the weekly sheet, so that saving the week cannot change it.
        entry.TimesheetPeriodId = null;
        entry.Status = PrjTimesheetVocabulary.EntrySubmitted;
        entry.SubmittedAt = clock.GetUtcNow().UtcDateTime;
        entry.ApprovalStatus = PrjTimesheetVocabulary.Pending;
        entry.RejectionReason = null;
        entry.RejectedBy = null;
        entry.RejectedAt = null;
        entry.PmRejectionReason = null;
        entry.PmApprovedBy = null;
        entry.PmApprovedAt = null;
        entries.Update(entry);
        await book.SettleAsync(entry.UserId, entry.WorkDate, [week], cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimeEntryDto>(entry);
    }
}

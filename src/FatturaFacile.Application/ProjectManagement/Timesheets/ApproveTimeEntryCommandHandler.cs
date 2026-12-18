// <copyright file="ApproveTimeEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ProjectManagement;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="ApproveTimeEntryCommand"/>.</summary>
/// <param name="book">The shared rules.</param>
/// <param name="people">The person rules.</param>
/// <param name="decisions">The approval decisions.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class ApproveTimeEntryCommandHandler(TimeEntryBook book, TimesheetAccess people, TimesheetDecisions decisions, IMapper mapper, TimeProvider clock)
    : IRequestHandler<ApproveTimeEntryCommand, TimeEntryDto>
{
    /// <inheritdoc/>
    public Task<TimeEntryDto> Handle(ApproveTimeEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeEntryDto> HandleCoreAsync(ApproveTimeEntryCommand request, CancellationToken cancellationToken)
    {
        var entry = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var project = await book.ProjectAsync(entry.ProjectId, cancellationToken).ConfigureAwait(false);
        await people.EnsureCanDecideEntryAsync(project, entry, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(entry.Status, PrjTimesheetVocabulary.EntrySubmitted, StringComparison.Ordinal))
        {
            throw TimesheetErrors.ApproveEntryOnlySubmitted(entry.Status);
        }

        if (entry.TimesheetPeriodId is not null)
        {
            throw TimesheetErrors.EntryInWeek();
        }

        entry.ApprovalStatus = PrjTimesheetVocabulary.Approved;
        entry.PmApprovedBy = people.Me();
        entry.PmApprovedAt = clock.GetUtcNow().UtcDateTime;
        await decisions.BookAsync(entry, cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimeEntryDto>(entry);
    }
}

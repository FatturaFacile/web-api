// <copyright file="RejectEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="RejectEntryCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="entries">The entries.</param>
/// <param name="projects">The projects.</param>
/// <param name="sheets">The sheets.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RejectEntryCommandHandler(TimesheetAccess access, IRepository<PrjTimeEntry> entries, IRepository<PrjProject> projects, WeeklyTimesheets sheets, TimesheetDecisions decisions, IMapper mapper)
    : IRequestHandler<RejectEntryCommand, TimesheetPeriodDto>
{
    /// <inheritdoc/>
    public Task<TimesheetPeriodDto> Handle(RejectEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimesheetPeriodDto> HandleCoreAsync(RejectEntryCommand request, CancellationToken cancellationToken)
    {

        var entry = await entries.GetByIdAsync(request.EntryId, cancellationToken).ConfigureAwait(false);
        if (entry?.TimesheetPeriodId is not { } periodId)
        {
            throw TimesheetErrors.EntryNotFound();
        }

        var project = await projects.GetByIdAsync(entry.ProjectId, cancellationToken).ConfigureAwait(false) ?? throw PrjErrors.ProjectNotFound();
        await access.EnsureCanDecideEntryAsync(project, entry, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(entry.Status, PrjTimesheetVocabulary.EntrySubmitted, StringComparison.Ordinal))
        {
            throw TimesheetErrors.RejectEntryOnlySubmitted(entry.Status);
        }

        var period = await sheets.RequireAsync(periodId, cancellationToken).ConfigureAwait(false);
        await decisions.ReturnAsync(period, request.Reason.Value!, entry.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimesheetPeriodDto>(period);
    }
}

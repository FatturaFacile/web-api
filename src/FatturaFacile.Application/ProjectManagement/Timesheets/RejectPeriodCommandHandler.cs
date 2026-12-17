// <copyright file="RejectPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="RejectPeriodCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="sheets">The sheets.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RejectPeriodCommandHandler(TimesheetAccess access, WeeklyTimesheets sheets, TimesheetDecisions decisions, IMapper mapper)
    : IRequestHandler<RejectPeriodCommand, TimesheetPeriodDto>
{
    /// <inheritdoc/>
    public Task<TimesheetPeriodDto> Handle(RejectPeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimesheetPeriodDto> HandleCoreAsync(RejectPeriodCommand request, CancellationToken cancellationToken)
    {

        var period = await sheets.RequireAsync(request.PeriodId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanDecideAsync(period, cancellationToken).ConfigureAwait(false);
        await decisions.ReturnAsync(period, request.Reason.Value!, flaggedEntryId: null, cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimesheetPeriodDto>(period);
    }
}

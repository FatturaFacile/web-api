// <copyright file="ApprovePeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ProjectManagement;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="ApprovePeriodCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="sheets">The sheets.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class ApprovePeriodCommandHandler(TimesheetAccess access, WeeklyTimesheets sheets, TimesheetDecisions decisions, IMapper mapper, TimeProvider clock)
    : IRequestHandler<ApprovePeriodCommand, TimesheetPeriodDto>
{
    /// <inheritdoc/>
    public Task<TimesheetPeriodDto> Handle(ApprovePeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimesheetPeriodDto> HandleCoreAsync(ApprovePeriodCommand request, CancellationToken cancellationToken)
    {

        var period = await sheets.RequireAsync(request.PeriodId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanDecideAsync(period, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(period.Status, PrjTimesheetVocabulary.Submitted, StringComparison.Ordinal))
        {
            throw TimesheetErrors.ApprovePeriodOnlySubmitted(period.Status);
        }

        period.LineManagerApprovedBy = access.Me();
        period.LineManagerApprovedAt = clock.GetUtcNow().UtcDateTime;
        await decisions.FinalizeAsync(period, cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimesheetPeriodDto>(period);
    }
}

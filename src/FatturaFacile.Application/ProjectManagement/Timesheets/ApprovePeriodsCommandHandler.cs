// <copyright file="ApprovePeriodsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="ApprovePeriodsCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="periods">The periods.</param>
/// <param name="sheets">The sheets.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="clock">The clock.</param>
public sealed class ApprovePeriodsCommandHandler(TimesheetAccess access, IRepository<PrjTimesheetPeriod> periods, WeeklyTimesheets sheets, TimesheetDecisions decisions, TimeProvider clock)
    : IRequestHandler<ApprovePeriodsCommand, ApprovedCountDto>
{
    /// <inheritdoc/>
    public Task<ApprovedCountDto> Handle(ApprovePeriodsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ApprovedCountDto> HandleCoreAsync(ApprovePeriodsCommand request, CancellationToken cancellationToken)
    {

        var ids = request.PeriodIds.ToList();
        var found = await periods.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        foreach (var period in found)
        {
            await access.EnsureCanDecideAsync(period, cancellationToken).ConfigureAwait(false);
        }

        var approved = 0;
        foreach (var row in found.Where(p => string.Equals(p.Status, PrjTimesheetVocabulary.Submitted, StringComparison.Ordinal)))
        {
            var period = await sheets.RequireAsync(row.Id, cancellationToken).ConfigureAwait(false);
            period.LineManagerApprovedBy = access.Me();
            period.LineManagerApprovedAt = clock.GetUtcNow().UtcDateTime;
            await decisions.FinalizeAsync(period, cancellationToken).ConfigureAwait(false);
            approved++;
        }

        return new ApprovedCountDto { Approved = approved };
    }
}

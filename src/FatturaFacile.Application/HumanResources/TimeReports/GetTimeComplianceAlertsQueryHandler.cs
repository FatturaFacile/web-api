// <copyright file="GetTimeComplianceAlertsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Handles <see cref="GetTimeComplianceAlertsQuery"/>: only the owners and administrators of the company ask for alerts.</summary>
/// <param name="actors">The actors.</param>
/// <param name="events">The clock events.</param>
/// <param name="days">The daily records.</param>
/// <param name="profiles">The recording profiles.</param>
public sealed class GetTimeComplianceAlertsQueryHandler(TimeActors actors, IRepository<ClockEvent> events, IRepository<DailyTimeRecord> days, IRepository<TimeProfile> profiles)
    : IRequestHandler<GetTimeComplianceAlertsQuery, IReadOnlyList<TimeComplianceAlertDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<TimeComplianceAlertDto>> Handle(GetTimeComplianceAlertsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<TimeComplianceAlertDto>> HandleCoreAsync(GetTimeComplianceAlertsQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var employeeId = request.EmployeeId ?? actors.RequireUserId();
        var from = request.From!.Value;
        var to = request.To!.Value;
        var jurisdiction = request.Jurisdiction?.ToUpperInvariant()
            ?? (await profiles.ListAsync(x => x.UserId == employeeId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.Jurisdiction
            ?? TimeJurisdictions.Switzerland;
        var records = await days.ListAsync(x => x.UserId == employeeId && x.WorkDate >= from && x.WorkDate <= to, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(jurisdiction, TimeJurisdictions.Italy, StringComparison.Ordinal))
        {
            return [.. SwitzerlandComplianceCalculator.CheckDailyBreaks(records), .. SwitzerlandComplianceCalculator.CheckQualifyingBreaks(records)];
        }

        var start = TimeClock.StartOfDayUtc(from);
        var end = TimeClock.StartOfDayUtc(to.AddDays(1));
        var clockEvents = await events.ListAsync(x => x.UserId == employeeId && x.VoidedAt == null && x.OccurredAt >= start && x.OccurredAt < end, cancellationToken).ConfigureAwait(false);
        return [.. ItalyComplianceCalculator.CheckRestPeriods(clockEvents), .. ItalyComplianceCalculator.CheckWeekly48Hours(records)];
    }
}

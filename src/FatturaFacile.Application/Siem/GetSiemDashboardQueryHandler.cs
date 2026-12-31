// <copyright file="GetSiemDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Siem;
using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Handles <see cref="GetSiemDashboardQuery"/>.</summary>
/// <param name="logs">The logs.</param>
/// <param name="errors">The errors.</param>
/// <param name="sessions">The sessions.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetSiemDashboardQueryHandler(
    IRepository<UserAccessLog> logs,
    IRepository<TechnicalErrorLog> errors,
    IRepository<UserSession> sessions,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    SiemSessionPresenter presenter)
    : IRequestHandler<GetSiemDashboardQuery, SiemDashboardDto>
{
    /// <inheritdoc/>
    public Task<SiemDashboardDto> Handle(GetSiemDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SiemDashboardDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenant = SiemScope.Tenant(tenants);
        var since = clock.UtcNow.AddDays(-1);
        var oldest = await presenter.OldestLiveStartAsync(tenant, cancellationToken).ConfigureAwait(false);
        var recent = await logs.ListAsync(l => l.OccurredAt >= since, cancellationToken).ConfigureAwait(false);
        var http4xx = await errors.CountAsync(e => e.OccurredAt >= since && e.HttpStatusCode >= 400 && e.HttpStatusCode < 500, cancellationToken).ConfigureAwait(false);
        var http5xx = await errors.CountAsync(e => e.OccurredAt >= since && e.HttpStatusCode >= 500, cancellationToken).ConfigureAwait(false);
        var bruteForce = recent.Count(l => string.Equals(l.Anomaly, AccessAnomalies.BruteForce, StringComparison.Ordinal));
        var travel = recent.Count(l => string.Equals(l.Anomaly, AccessAnomalies.ImpossibleTravel, StringComparison.Ordinal));
        var kpis = new SiemKpisDto
        {
            ActiveSessions = await sessions.CountAsync(s => s.TenantId == tenant && s.RevokedAt == null && s.StartedAt >= oldest, cancellationToken).ConfigureAwait(false),
            FailedLogins = recent.Count(l => string.Equals(l.EventType, AccessEventTypes.LoginFailed, StringComparison.Ordinal) || string.Equals(l.EventType, AccessEventTypes.MfaChallengeFailed, StringComparison.Ordinal)),
            SecurityAlerts = bruteForce + travel,
            BruteForce = bruteForce,
            ImpossibleTravel = travel,
            Http4xx = http4xx,
            Http5xx = http5xx,
            ErrorsPerHour = Math.Round((http4xx + http5xx) / 24d, 2, MidpointRounding.ToEven),
            DeadLetterJobs = await errors.CountAsync(e => e.OccurredAt >= since && e.ServiceComponent == ServiceComponents.QueueWorker, cancellationToken).ConfigureAwait(false),
        };
        var origins = recent
            .Where(l => l.GeoCountryCode is not null
                && (string.Equals(l.EventType, AccessEventTypes.LoginSuccess, StringComparison.Ordinal) || string.Equals(l.EventType, AccessEventTypes.ImpossibleTravelAlert, StringComparison.Ordinal)))
            .GroupBy(l => (l.GeoCountryCode, l.GeoCity))
            .Select(g => new SignInOriginDto
            {
                CountryCode = g.Key.GeoCountryCode!,
                City = g.Key.GeoCity,
                Latitude = g.Max(l => l.GeoLatitude),
                Longitude = g.Max(l => l.GeoLongitude),
                Logins = g.Count(l => string.Equals(l.EventType, AccessEventTypes.LoginSuccess, StringComparison.Ordinal)),
                Anomalous = g.Any(l => string.Equals(l.Anomaly, AccessAnomalies.ImpossibleTravel, StringComparison.Ordinal)),
            })
            .OrderByDescending(o => o.Logins)
            .Take(100);
        return new SiemDashboardDto { Kpis = kpis, Origins = [.. origins] };
    }
}

// <copyright file="GetPublicStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="GetPublicStatusQuery"/>.</summary>
/// <param name="incidents">The incidents.</param>
/// <param name="windows">The maintenance windows.</param>
/// <param name="connectors">The connector states.</param>
/// <param name="days">The daily availability.</param>
/// <param name="slo">The objectives.</param>
/// <param name="executor">The query executor.</param>
/// <param name="cache">The cache.</param>
/// <param name="options">The settings.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPublicStatusQueryHandler(
    IRepository<AlertIncident> incidents,
    IRepository<MaintenanceWindow> windows,
    IRepository<ConnectorStatus> connectors,
    IRepository<StatusDay> days,
    SloCalculator slo,
    IQueryExecutor executor,
    PublicStatusCache cache,
    IOptions<ObservabilityOptions> options,
    IDateTimeProvider clock,
    IMapper mapper)
    : IRequestHandler<GetPublicStatusQuery, PublicStatusDto>
{
    private const int HistoryDays = 90;
    private const int UpcomingDays = 30;
    private const int IncidentLimit = 50;
    private const string Sdi = "sdi";

    /// <inheritdoc/>
    public async Task<PublicStatusDto> Handle(GetPublicStatusQuery request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var seconds = options.Value.StatusPageCacheSeconds;
        if (seconds > 0 && cache.Get(now) is { } cached)
        {
            return cached;
        }

        var page = await BuildAsync(now, cancellationToken).ConfigureAwait(false);
        if (seconds > 0)
        {
            cache.Set(page, now.AddSeconds(seconds));
        }

        return page;
    }

    private static string Status(string component, List<MaintenanceWindowDto> maintenance, IReadOnlyList<AlertIncident> open, string? sdi)
    {
        if (maintenance.Exists(w => w.Components.Count == 0 || w.Components.Contains(component, StringComparer.Ordinal)))
        {
            return ConnectorStates.Maintenance;
        }

        var status = FromIncidents(component, open);
        var followsSdi = string.Equals(component, StatusComponents.ElectronicInvoicing, StringComparison.Ordinal)
            && (string.Equals(sdi, ConnectorStates.Outage, StringComparison.Ordinal) || string.Equals(sdi, ConnectorStates.Degraded, StringComparison.Ordinal));
        return followsSdi ? ConnectorStates.Worst([status, sdi!]) : status;
    }

    private static string FromIncidents(string component, IReadOnlyList<AlertIncident> open)
    {
        var severities = open.Where(i => string.Equals(i.Component, component, StringComparison.Ordinal)).Select(i => i.Severity).ToHashSet(StringComparer.Ordinal);
        return severities switch
        {
            _ when severities.Contains(AlertSeverities.Critical) => ConnectorStates.Outage,
            _ when severities.Contains(AlertSeverities.Warning) => ConnectorStates.Degraded,
            _ => ConnectorStates.Operational,
        };
    }

    private async Task<PublicStatusDto> BuildAsync(DateTime now, CancellationToken cancellationToken)
    {
        var horizon = now.AddDays(UpcomingDays);
        var rows = await executor.ToListAsync(
            windows.Query().Where(w => w.TenantId == null && w.EndsAt >= now && w.StartsAt <= horizon).OrderBy(w => w.StartsAt),
            cancellationToken).ConfigureAwait(false);
        var maintenance = mapper.Map<List<MaintenanceWindowDto>>(rows);
        var active = maintenance.Where(w => w.StartsAt <= now).ToList();

        // The component status must not depend on publication: every unresolved platform incident counts.
        var open = await incidents.ListAsync(i => i.TenantId == null && i.Status != IncidentStatuses.Resolved, cancellationToken).ConfigureAwait(false);
        var since = now.AddDays(-HistoryDays);
        var published = await executor.ToListAsync(
            incidents.Query()
                .Where(i => i.IsPublic && i.TenantId == null && (i.Status != IncidentStatuses.Resolved || i.ResolvedAt >= since))
                .OrderByDescending(i => i.OpenedAt)
                .Take(IncidentLimit),
            cancellationToken).ConfigureAwait(false);
        var shown = mapper.Map<List<PublicIncidentDto>>(published);

        var sdi = await connectors.ListAsync(c => c.ConnectorKey == Sdi, cancellationToken).ConfigureAwait(false);
        var from = DateOnly.FromDateTime(now).AddDays(1 - HistoryDays);
        var stored = await days.ListAsync(d => d.Day >= from, cancellationToken).ConfigureAwait(false);
        var history = stored.ToDictionary(d => (d.Component, d.Day), d => d.Availability);
        var reports = await slo.ReportAsync(StatusComponents.All, cancellationToken).ConfigureAwait(false);

        var components = reports.Select(r => new PublicComponentDto
        {
            Key = r.Component,
            Status = Status(r.Component, active, open, sdi.Count > 0 ? sdi[0].Status : null),
            UptimePercent = r.AvailabilityPercent,
            SloTargetPercent = r.Objective.AvailabilityTarget,
            SloStatus = r.Status,
            ErrorBudgetRemainingPercent = r.ErrorBudget.RemainingPercent,
            History =
            [
                .. Enumerable.Range(0, HistoryDays)
                    .Select(from.AddDays)
                    .Select(day => new PublicUptimeDayDto(day, history.TryGetValue((r.Component, day), out var value) ? value : null)),
            ],
        }).ToList();

        return new PublicStatusDto(
            ConnectorStates.Worst(components.Select(c => c.Status)),
            components,
            new PublicIncidentsDto(
                [.. shown.Where(i => !string.Equals(i.Status, IncidentStatuses.Resolved, StringComparison.Ordinal))],
                [.. shown.Where(i => string.Equals(i.Status, IncidentStatuses.Resolved, StringComparison.Ordinal))]),
            new PublicMaintenanceDto(active, [.. maintenance.Where(w => w.StartsAt > now)]),
            now);
    }
}

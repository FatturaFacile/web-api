// <copyright file="ConnectorStatusService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Observability;

/// <summary>Records probes, keeps the current state of each connector and presents it.</summary>
/// <param name="checks">The probes.</param>
/// <param name="statuses">The states.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="settings">The thresholds.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="options">The settings.</param>
public sealed class ConnectorStatusService(
    IRepository<ConnectorCheck> checks,
    IRepository<ConnectorStatus> statuses,
    IUnitOfWork unitOfWork,
    ProfilerSettingsStore settings,
    IDateTimeProvider clock,
    IMapper mapper,
    IOptions<ObservabilityOptions> options)
{
    /// <summary>Stores a probe and updates the state.</summary>
    /// <param name="key">The connector.</param>
    /// <param name="result">The outcome.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(string key, ProbeResult result, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(result);
        return RecordCoreAsync(key, result, cancellationToken);
    }

    /// <summary>Declares or ends the maintenance of a connector.</summary>
    /// <param name="key">The connector.</param>
    /// <param name="maintenance">Whether it is under maintenance.</param>
    /// <param name="message">The announcement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task SetMaintenanceAsync(string key, bool maintenance, string? message, CancellationToken cancellationToken)
    {
        var row = await RowAsync(key, cancellationToken).ConfigureAwait(false);
        row.Maintenance = maintenance;
        row.MaintenanceMessage = maintenance ? message : null;
        await RefreshAsync(row, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Presents a connector.</summary>
    /// <param name="connector">The connector.</param>
    /// <param name="forAdministrator">Whether the technical details are included.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<ConnectorDto> ViewAsync(ConnectorDefinition connector, bool forAdministrator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(connector);
        return ViewCoreAsync(connector, forAdministrator, cancellationToken);
    }

    /// <summary>Lists the probes of a connector, oldest first.</summary>
    /// <param name="key">The connector.</param>
    /// <param name="hours">The window.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The probes.</returns>
    public async Task<IReadOnlyList<ConnectorCheckDto>> ChecksAsync(string key, int hours, CancellationToken cancellationToken)
    {
        var since = clock.UtcNow.AddHours(-hours);
        var rows = await checks.ListAsync(c => c.ConnectorKey == key && c.CheckedAt >= since, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(c => c.CheckedAt).Select(mapper.Map<ConnectorCheckDto>)];
    }

    private static double Uptime(IReadOnlyList<ConnectorCheck> rows) =>
        rows.Count == 0 ? 100 : Math.Round(rows.Count(c => c.Ok) * 100d / rows.Count, 2, MidpointRounding.ToEven);

    private static DateTime Hour(DateTime value) => new(value.Year, value.Month, value.Day, value.Hour, 0, 0, DateTimeKind.Utc);

    private async Task RecordCoreAsync(string key, ProbeResult result, CancellationToken cancellationToken)
    {
        await checks.AddAsync(
            new ConnectorCheck
            {
                ConnectorKey = key,
                Ok = result.Ok,
                HttpStatus = result.HttpStatus,
                LatencyMs = result.LatencyMs,
                TlsDaysRemaining = result.TlsDaysRemaining,
                TlsValid = result.TlsValid,
                Error = result.Error,
                CheckedAt = clock.UtcNow,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await RefreshAsync(await RowAsync(key, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    private async Task<ConnectorDto> ViewCoreAsync(ConnectorDefinition connector, bool forAdministrator, CancellationToken cancellationToken)
    {
        var key = connector.Key;
        var rows = await statuses.ListAsync(s => s.ConnectorKey == key, cancellationToken).ConfigureAwait(false);
        var row = rows.Count > 0 ? rows[0] : null;
        var history = await HourlyAsync(key, cancellationToken).ConfigureAwait(false);
        return new ConnectorDto
        {
            Key = key,
            NameCode = connector.NameCode,
            Country = connector.Country,
            Group = connector.Group,
            Status = row?.Status ?? ConnectorStates.Operational,
            Uptime24H = row?.Uptime24H ?? 100,
            Uptime7D = row?.Uptime7D ?? 100,
            AvgLatencyMs = row?.AvgLatencyMs,
            LastLatencyMs = row?.LastLatencyMs,
            LastCheckedAt = row?.LastCheckedAt,
            LastError = forAdministrator ? row?.LastError : null,
            TlsDaysRemaining = forAdministrator ? row?.TlsDaysRemaining : null,
            MaintenanceMessage = row is { Maintenance: true } ? row.MaintenanceMessage : null,
            History = history,
        };
    }

    private async Task<ConnectorStatus> RowAsync(string key, CancellationToken cancellationToken)
    {
        var rows = await statuses.ListAsync(s => s.ConnectorKey == key, cancellationToken).ConfigureAwait(false);
        if (rows.Count > 0)
        {
            statuses.Update(rows[0]);
            return rows[0];
        }

        var row = new ConnectorStatus { ConnectorKey = key };
        await statuses.AddAsync(row, cancellationToken).ConfigureAwait(false);
        return row;
    }

    private async Task RefreshAsync(ConnectorStatus row, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var week = now.AddDays(-7);
        var key = row.ConnectorKey;
        var rows = await checks.ListAsync(c => c.ConnectorKey == key && c.CheckedAt >= week, cancellationToken).ConfigureAwait(false);
        var recent = rows.OrderByDescending(c => c.CheckedAt).ToList();
        var day = recent.Where(c => c.CheckedAt >= now.AddDays(-1)).ToList();
        var latencies = day.Where(c => c.Ok && c.LatencyMs is not null).Select(c => (double)c.LatencyMs!.Value).ToList();
        var thresholds = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var last = recent.Count > 0 ? recent[0] : null;

        row.Uptime24H = Uptime(day);
        row.Uptime7D = Uptime(recent);
        row.AvgLatencyMs = latencies.Count == 0 ? null : (int)Math.Round(latencies.Average(), MidpointRounding.ToEven);
        row.LastLatencyMs = last?.LatencyMs;
        row.LastCheckedAt = last?.CheckedAt;
        row.LastError = last is { Ok: false } ? last.Error : null;
        row.TlsDaysRemaining = last?.TlsDaysRemaining;
        var state = ConnectorEvaluation.Evaluate(recent, row.Uptime24H, thresholds.AlertConnectorLatencyMs, row.Maintenance, options.Value);
        if (row.StatusChangedAt is null || !string.Equals(row.Status, state, StringComparison.Ordinal))
        {
            row.Status = state;
            row.StatusChangedAt = now;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<ConnectorBucketDto>> HourlyAsync(string key, CancellationToken cancellationToken)
    {
        var end = Hour(clock.UtcNow);
        var start = end.AddHours(-23);
        var rows = await checks.ListAsync(c => c.ConnectorKey == key && c.CheckedAt >= start, cancellationToken).ConfigureAwait(false);
        var slow = (await settings.GetAsync(cancellationToken).ConfigureAwait(false)).AlertConnectorLatencyMs;
        var byHour = rows.ToLookup(c => Hour(c.CheckedAt));
        var buckets = new List<ConnectorBucketDto>(24);
        for (var hour = start; hour <= end; hour = hour.AddHours(1))
        {
            var group = byHour[hour].ToList();
            var failed = group.Count(c => !c.Ok);
            var state = ConnectorStates.Operational;
            if (group.Count == 0)
            {
                state = "unknown";
            }
            else if (failed * 2 > group.Count)
            {
                state = ConnectorStates.Outage;
            }
            else if (failed > 0 || group.Exists(c => c.LatencyMs > slow))
            {
                state = ConnectorStates.Degraded;
            }

            buckets.Add(new ConnectorBucketDto(hour.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture), state));
        }

        return buckets;
    }
}

// <copyright file="AccessAuditRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Siem;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Siem;

/// <summary>
/// Appends the access audit log and reacts to threats: brute force bursts and impossible travel. A failure of the audit
/// never fails the authentication itself.
/// </summary>
/// <param name="ledger">The ledger.</param>
/// <param name="client">The client of the request.</param>
/// <param name="geo">The geolocation.</param>
/// <param name="responder">The reaction to threats.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The settings.</param>
/// <param name="logger">The logger.</param>
public sealed partial class AccessAuditRecorder(
    ISiemLedger ledger,
    ISiemClientContext client,
    GeoIpResolver geo,
    SiemThreatResponder responder,
    IDateTimeProvider clock,
    IOptions<SiemOptions> options,
    ILogger<AccessAuditRecorder> logger)
{
    /// <summary>Records an event.</summary>
    /// <param name="attempt">The event.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(AccessAttempt attempt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(attempt);
        return options.Value.Enabled ? RecordSafelyAsync(attempt, cancellationToken) : Task.CompletedTask;
    }

    [LoggerMessage(EventId = 3101, Level = LogLevel.Error, Message = "The access event {EventType} could not be recorded")]
    private static partial void NotRecorded(ILogger logger, Exception exception, string eventType);

    private static bool IsFailure(string eventType) => string.Equals(eventType, AccessEventTypes.LoginFailed, StringComparison.Ordinal)
        || string.Equals(eventType, AccessEventTypes.MfaChallengeFailed, StringComparison.Ordinal);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "The audit must never block the authentication.")]
    private async Task RecordSafelyAsync(AccessAttempt attempt, CancellationToken cancellationToken)
    {
        try
        {
            await RecordCoreAsync(attempt, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            NotRecorded(logger, exception, attempt.EventType);
        }
    }

    private async Task RecordCoreAsync(AccessAttempt attempt, CancellationToken cancellationToken)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var (key, value) in attempt.Metadata ?? new Dictionary<string, object?>(StringComparer.Ordinal))
        {
            metadata[key] = value is string text ? TelemetryRedactor.Redact(text) : value;
        }

        var masked = SiemClient.MaskEmail(attempt.Email);
        var (anomaly, first) = IsFailure(attempt.EventType)
            ? await BruteForceAsync(attempt.UserId, masked, metadata, cancellationToken).ConfigureAwait(false)
            : (null, false);
        var location = geo.Resolve(client);
        var log = await ledger.AppendAsync(Entry(attempt, masked, location, attempt.EventType, anomaly, metadata), cancellationToken).ConfigureAwait(false);
        if (first && attempt.TenantId is { } tenant)
        {
            var values = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["ip"] = client.IpAddress,
                ["count"] = metadata["failures_in_window"],
                ["minutes"] = options.Value.BruteForceWindowMinutes,
            };
            await responder.AlertAsync(new SiemAlert(tenant, "brute_force", values), cancellationToken).ConfigureAwait(false);
        }

        if (string.Equals(attempt.EventType, AccessEventTypes.LoginSuccess, StringComparison.Ordinal) && attempt.UserId is { } userId)
        {
            await AssessTravelAsync(attempt, masked, location, log, userId, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<(string? Anomaly, bool First)> BruteForceAsync(Guid? userId, string? masked, Dictionary<string, object?> metadata, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var since = clock.UtcNow.AddMinutes(-settings.BruteForceWindowMinutes);
        var byAddress = client.IpAddress is { } ip ? await ledger.CountFailuresByAddressAsync(ip, since, cancellationToken).ConfigureAwait(false) + 1 : 0;
        var byAccount = userId is not null || masked is not null
            ? await ledger.CountFailuresByAccountAsync(userId, masked, since, cancellationToken).ConfigureAwait(false) + 1
            : 0;
        var account = byAccount >= settings.BruteForceAccountThreshold;
        if (!account && byAddress < settings.BruteForceAddressThreshold)
        {
            return (null, false);
        }

        var count = account ? byAccount : byAddress;
        metadata["failures_in_window"] = count;
        metadata["detected_by"] = account ? "account" : "ip";
        return (AccessAnomalies.BruteForce, count == (account ? settings.BruteForceAccountThreshold : settings.BruteForceAddressThreshold));
    }

    private UserAccessLog Entry(AccessAttempt attempt, string? masked, GeoLocation location, string eventType, string? anomaly, IDictionary<string, object?> metadata) => new()
    {
        TenantId = attempt.TenantId,
        EventType = eventType,
        Anomaly = anomaly,
        UserId = attempt.UserId,
        EmailAttempted = masked,
        IpAddress = client.IpAddress,
        GeoCountryCode = location.Country,
        GeoCity = location.City,
        GeoLatitude = location.Latitude is { } latitude ? Math.Round(latitude, 7, MidpointRounding.ToEven) : null,
        GeoLongitude = location.Longitude is { } longitude ? Math.Round(longitude, 7, MidpointRounding.ToEven) : null,
        UserAgent = SiemClient.Truncate(client.UserAgent, 512),
        ClientPlatform = attempt.Platform ?? SiemClient.Platform(client),
        DeviceFingerprint = SiemClient.Fingerprint(client),
        IsSysadminAction = attempt.IsSysadminAction,
        MetadataJson = JsonSerializer.Serialize(metadata),
        OccurredAt = clock.UtcNow,
    };

    private async Task AssessTravelAsync(AccessAttempt attempt, string? masked, GeoLocation location, UserAccessLog log, Guid userId, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        if (!settings.ImpossibleTravelEnabled || location is not { Latitude: { } latitude, Longitude: { } longitude })
        {
            return;
        }

        var previous = await ledger.LastLocatedSignInAsync(userId, clock.UtcNow.AddHours(-24), log.Id, cancellationToken).ConfigureAwait(false);
        if (previous is not { GeoLatitude: { } fromLatitude, GeoLongitude: { } fromLongitude })
        {
            return;
        }

        var distance = ImpossibleTravelDetector.DistanceKm((fromLatitude, fromLongitude), (latitude, longitude));
        var elapsed = log.OccurredAt - previous.OccurredAt;
        if (ImpossibleTravelDetector.ImpossibleSpeed(distance, elapsed, settings.MaxSpeedKmh, settings.MinDistanceKm) is not { } speed)
        {
            return;
        }

        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["distance_km"] = Math.Round(distance, 1, MidpointRounding.ToEven),
            ["elapsed_seconds"] = (long)elapsed.TotalSeconds,
            ["speed_kmh"] = Math.Round(speed, 1, MidpointRounding.ToEven),
            ["from_country"] = previous.GeoCountryCode,
            ["from_city"] = previous.GeoCity,
            ["trigger_log_id"] = log.Id,
        };
        _ = await ledger.AppendAsync(Entry(attempt, masked, location, AccessEventTypes.ImpossibleTravelAlert, AccessAnomalies.ImpossibleTravel, metadata), cancellationToken).ConfigureAwait(false);
        await responder.BlockAsync(userId, client.IpAddress, cancellationToken).ConfigureAwait(false);
        if (attempt.TenantId is { } tenant)
        {
            var values = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["ip"] = client.IpAddress,
                ["from"] = $"{previous.GeoCity} {previous.GeoCountryCode}".Trim(),
                ["to"] = $"{location.City} {location.Country}".Trim(),
                ["distance"] = (long)distance,
                ["speed"] = (long)speed,
            };
            await responder.AlertAsync(new SiemAlert(tenant, "impossible_travel", values), cancellationToken).ConfigureAwait(false);
        }
    }
}

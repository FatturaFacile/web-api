// <copyright file="AttendancePunches.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.HumanResources.SelfService;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Records the punches of the time clock on top of the working time of the human resources module. It checks the recording mode of the
/// employee, verifies the position against the geofences at this instant only, and keeps the result next to the clock event.
/// </summary>
/// <param name="own">The employee of the caller.</param>
/// <param name="actors">The caller.</param>
/// <param name="recorder">The writer of the clock events.</param>
/// <param name="profiles">The regime of the employees.</param>
/// <param name="settings">The company configuration.</param>
/// <param name="sites">The geofence sites.</param>
/// <param name="details">The attendance details.</param>
/// <param name="events">The clock events.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class AttendancePunches(
    OwnEmployee own,
    TimeActors actors,
    TimeRecorder recorder,
    AttendanceProfiles profiles,
    AttendanceSettings settings,
    IRepository<AttGeofenceSite> sites,
    IRepository<AttClockDetail> details,
    IRepository<ClockEvent> events,
    TimeProvider clock)
{
    private const char SsidSeparator = '\n';

    /// <summary>Splits the stored Wi-Fi names.</summary>
    /// <param name="stored">The stored text.</param>
    /// <returns>The names.</returns>
    public static IReadOnlyList<string> SplitSsids(string? stored) =>
        string.IsNullOrWhiteSpace(stored) ? [] : [.. stored.Split(SsidSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];

    /// <summary>Computes the digest that makes a repeated punch recognizable.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="kind">The punch kind.</param>
    /// <param name="at">The instant, cut to the minute.</param>
    /// <param name="channel">The channel.</param>
    /// <param name="device">The badge or device.</param>
    /// <returns>The digest.</returns>
    public static string Digest(Guid userId, string kind, DateTime at, string channel, string? device)
    {
        var text = string.Create(CultureInfo.InvariantCulture, $"{userId:D}|{kind}|{at:yyyy-MM-ddTHH:mm}|{channel}|{device}");
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    /// <summary>Records a punch of the caller.</summary>
    /// <param name="command">The punch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recorded punch.</returns>
    public Task<AttPunchRecorded> RecordAsync(RecordPunchCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return RecordCoreAsync(command, cancellationToken);
    }

    private static GeofenceMatch? Match(RecordPunchCommand command, IReadOnlyList<AttGeofenceSite> active)
    {
        var latitude = command.Latitude.Or(fallback: null);
        var longitude = command.Longitude.Or(fallback: null);
        var wifi = command.WifiSsid.Or(fallback: null);
        var hasInput = (latitude is not null && longitude is not null) || !string.IsNullOrWhiteSpace(wifi);
        if (!hasInput)
        {
            return null;
        }

        var snapshots = active
            .Select(s => new GeofenceSiteSnapshot(s.Id, (double)s.Latitude, (double)s.Longitude, s.RadiusMeters, SplitSsids(s.AllowedWifiSsids)))
            .ToList();
        return GeofenceVerifier.Verify(snapshots, (double?)latitude, (double?)longitude, wifi, command.SiteId.Or(fallback: null));
    }

    private static void EnforceGeofence(AttSetting setting, string workMode, bool consented, GeofenceMatch? match, bool anySite)
    {
        var strict = string.Equals(setting.GeofenceEnforcementMode, AttEnforcementModes.StrictBlock, StringComparison.Ordinal);
        if (!strict || !anySite || !string.Equals(workMode, AttWorkModes.OnSiteOffice, StringComparison.Ordinal))
        {
            return;
        }

        if (!consented)
        {
            throw AttErrors.GpsConsentRequired();
        }

        if (match is null || !(match.WithinGeofence || match.WifiMatched))
        {
            throw AttErrors.OutsideGeofence(match?.SiteId, match?.DistanceMeters);
        }
    }

    private async Task<AttPunchRecorded> RecordCoreAsync(RecordPunchCommand command, CancellationToken cancellationToken)
    {
        _ = await own.GetAsync(cancellationToken).ConfigureAwait(false);
        var userId = actors.RequireUserId();
        var kind = command.Kind.Value!;
        var workMode = command.WorkMode.Or(fallback: null) ?? AttWorkModes.OnSiteOffice;
        var channel = command.Channel.Or(fallback: null) ?? AttChannels.Web;
        var device = command.BadgeOrDeviceIdentifier.Or(fallback: null);
        var at = TimeClock.StartOfMinute(clock.GetUtcNow().UtcDateTime);
        var hash = Digest(userId, kind, at, channel, device);

        var known = (await details.ListAsync(d => d.PayloadHash == hash, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (known is not null && await events.GetByIdAsync(known.ClockEventId, cancellationToken).ConfigureAwait(false) is { } earlier)
        {
            return new AttPunchRecorded(earlier, known, Duplicate: true);
        }

        var regime = await profiles.RegimeAsync(userId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(regime.RecordingMode, TimeRecordingMode.Detailed, StringComparison.Ordinal))
        {
            throw AttErrors.PunchesNotAllowed(regime.RecordingMode);
        }

        var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var tracking = !string.Equals(setting.GeofenceEnforcementMode, AttEnforcementModes.Disabled, StringComparison.Ordinal);
        var consented = !string.Equals(regime.Jurisdiction, AttJurisdictions.Italy, StringComparison.Ordinal) || regime.PrivacyNoticeAcknowledgedAt is not null;
        var captures = tracking && consented && AttWorkModes.CapturesPosition(workMode);
        var active = await sites.ListAsync(s => s.IsActive, cancellationToken).ConfigureAwait(false);
        var match = captures ? Match(command, active) : null;
        EnforceGeofence(setting, workMode, consented, match, active.Count > 0);

        var latitude = command.Latitude.Or(fallback: null);
        var longitude = command.Longitude.Or(fallback: null);
        var gps = captures && latitude is { } lat && longitude is { } lng ? new GpsPoint(lat, lng) : null;
        var input = new TimeEventInput(AttPunchKinds.ToEventType(kind), AttChannels.ToSource(channel), command.Notes.Or(fallback: null), AttWorkModes.ToLocation(workMode), WorkLocationNote: null);
        var created = await recorder.ClockAsync(userId, input, gps, cancellationToken).ConfigureAwait(false);
        var detail = new AttClockDetail
        {
            ClockEventId = created.Id,
            UserId = userId,
            WorkDate = TimeClock.LocalDay(created.OccurredAt),
            WorkMode = workMode,
            Channel = channel,
            SiteId = match?.SiteId,
            IsWithinGeofence = match?.WithinGeofence,
            WifiSsidMatched = match?.WifiMatched ?? false,
            DistanceMeters = match?.DistanceMeters,
            AccuracyMeters = captures && latitude is not null ? command.AccuracyMeters.Or(fallback: null) : null,
            BadgeOrDeviceIdentifier = device,
            PayloadHash = hash,
            IpAddress = command.IpAddress,
            DeviceInfo = command.DeviceInfo.Or(fallback: null),
        };
        await details.AddAsync(detail, cancellationToken).ConfigureAwait(false);
        return new AttPunchRecorded(created, detail, Duplicate: false);
    }
}

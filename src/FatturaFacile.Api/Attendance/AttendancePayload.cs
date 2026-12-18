// <copyright file="AttendancePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Attendance;
using FluentValidation;

namespace FatturaFacile.Api.Attendance;

/// <summary>Reads the bodies of the attendance endpoints.</summary>
public static class AttendancePayload
{
    /// <summary>Reads the body of a punch.</summary>
    /// <param name="body">The optional request body.</param>
    /// <param name="kind">The punch fixed by the route, null when the body names it.</param>
    /// <param name="ipAddress">The address of the caller.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordPunchCommand> PunchAsync(JsonElement? body, string? kind, string? ipAddress, IValidator<RecordPunchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var json = Object(body);
        var command = new RecordPunchCommand
        {
            Kind = kind is null ? reader.ReadString(json, "event_type") : new(kind),
            RequireWorkMode = kind is null,
            WorkMode = reader.ReadString(json, "work_mode"),
            Channel = reader.ReadString(json, "channel"),
            Latitude = reader.ReadDecimal(json, "latitude"),
            Longitude = reader.ReadDecimal(json, "longitude"),
            AccuracyMeters = reader.ReadInt(json, "accuracy_meters"),
            WifiSsid = reader.ReadString(json, "wifi_ssid"),
            SiteId = reader.ReadGuid(json, "virtual_geofence_site_id"),
            BadgeOrDeviceIdentifier = reader.ReadString(json, "badge_or_device_identifier"),
            DeviceInfo = reader.ReadString(json, "device_info"),
            Notes = reader.ReadString(json, "notes"),
            IpAddress = ipAddress,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the consent.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AcceptGpsConsentCommand> ConsentAsync(JsonElement body, IValidator<AcceptGpsConsentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new AcceptGpsConsentCommand { Accepted = reader.ReadBoolean(body, "accepted") }, validator, cancellationToken);
    }

    /// <summary>Reads the body of the daily entry.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordSimplifiedDayCommand> DayAsync(JsonElement body, IValidator<RecordSimplifiedDayCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordSimplifiedDayCommand
        {
            WorkDate = reader.ReadDateOnly(body, "work_date"),
            DurationMinutes = reader.ReadInt(body, "duration_minutes"),
            WorkMode = reader.ReadString(body, "work_mode"),
            Channel = reader.ReadString(body, "channel"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the settings.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveAttendanceSettingsCommand> SettingsAsync(JsonElement body, IValidator<SaveAttendanceSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveAttendanceSettingsCommand
        {
            DefaultCountryRegime = reader.ReadString(body, "default_country_regime"),
            StandardDailyMinutes = reader.ReadInt(body, "standard_daily_minutes"),
            StandardWeeklyMinutes = reader.ReadInt(body, "standard_weekly_minutes"),
            AnnualOvertimeCapMinutes = reader.ReadInt(body, "annual_overtime_cap_minutes"),
            GeofenceEnforcementMode = reader.ReadString(body, "geofence_enforcement_mode"),
            GpsPrivacyDisclosureKey = reader.ReadString(body, "gps_privacy_disclosure_key"),
            RetentionLockYears = reader.ReadInt(body, "retention_lock_years"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a site to create.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateGeofenceSiteCommand> CreateSiteAsync(JsonElement body, IValidator<CreateGeofenceSiteCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new CreateGeofenceSiteCommand { Fields = Site(reader, body) }, validator, cancellationToken);
    }

    /// <summary>Reads the body of a site to change.</summary>
    /// <param name="id">The site.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateGeofenceSiteCommand> UpdateSiteAsync(Guid id, JsonElement body, IValidator<UpdateGeofenceSiteCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new UpdateGeofenceSiteCommand { Id = id, Fields = Site(reader, body) }, validator, cancellationToken);
    }

    private static JsonElement Object(JsonElement? body) =>
        body is { ValueKind: JsonValueKind.Object } sent ? sent : JsonSerializer.SerializeToElement(new { });

    private static GeofenceSiteFields Site(JsonFieldReader reader, JsonElement body) => new()
    {
        Name = reader.ReadString(body, "name"),
        Code = reader.ReadString(body, "code"),
        Address = reader.ReadString(body, "address"),
        CountryCode = reader.ReadString(body, "country_code"),
        Latitude = reader.ReadDecimal(body, "latitude"),
        Longitude = reader.ReadDecimal(body, "longitude"),
        RadiusMeters = reader.ReadInt(body, "radius_meters"),
        AllowedWifiSsids = reader.ReadStringList(body, "allowed_wifi_ssids"),
        IsActive = reader.ReadBoolean(body, "is_active"),
    };
}

// <copyright file="UserAccessLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Domain.Siem;

/// <summary>One record of the access audit log (table "user_access_logs").</summary>
public sealed class UserAccessLog : ChainedRecord
{
    /// <summary>Gets or sets the event, one of <see cref="AccessEventTypes"/>.</summary>
    public string EventType { get; set; } = AccessEventTypes.LoginSuccess;

    /// <summary>Gets or sets the anomaly, one of <see cref="AccessAnomalies"/>.</summary>
    public string? Anomaly { get; set; }

    /// <summary>Gets or sets the account, when known.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the masked e-mail of the attempt.</summary>
    public string? EmailAttempted { get; set; }

    /// <summary>Gets or sets the client address.</summary>
    public string? IpAddress { get; set; }

    /// <summary>Gets or sets the ISO country of the address.</summary>
    public string? GeoCountryCode { get; set; }

    /// <summary>Gets or sets the city of the address.</summary>
    public string? GeoCity { get; set; }

    /// <summary>Gets or sets the latitude, rounded to 7 decimals.</summary>
    public double? GeoLatitude { get; set; }

    /// <summary>Gets or sets the longitude, rounded to 7 decimals.</summary>
    public double? GeoLongitude { get; set; }

    /// <summary>Gets or sets the user agent.</summary>
    public string? UserAgent { get; set; }

    /// <summary>Gets or sets the client kind, one of <see cref="ClientPlatforms"/>.</summary>
    public string ClientPlatform { get; set; } = ClientPlatforms.PublicApi;

    /// <summary>Gets or sets the device fingerprint.</summary>
    public string? DeviceFingerprint { get; set; }

    /// <summary>Gets or sets a value indicating whether an administrator acted.</summary>
    public bool IsSysadminAction { get; set; }

    /// <summary>Gets or sets the redacted details as a JSON object.</summary>
    public string MetadataJson { get; set; } = "{}";

    /// <inheritdoc/>
    public override void AddPayload(IDictionary<string, object?> payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        payload["event_type"] = EventType;
        payload["anomaly"] = Anomaly;
        payload["user_id"] = UserId;
        payload["email_attempted"] = EmailAttempted;
        payload["ip_address"] = IpAddress;
        payload["geo_country_code"] = GeoCountryCode;
        payload["geo_city"] = GeoCity;
        payload["geo_latitude"] = GeoLatitude?.ToString("F7", CultureInfo.InvariantCulture);
        payload["geo_longitude"] = GeoLongitude?.ToString("F7", CultureInfo.InvariantCulture);
        payload["user_agent"] = UserAgent;
        payload["client_platform"] = ClientPlatform;
        payload["device_fingerprint"] = DeviceFingerprint;
        payload["is_sysadmin_action"] = IsSysadminAction;
        payload["metadata"] = MetadataJson;
    }
}

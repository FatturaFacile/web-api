// <copyright file="RecordPunchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Clocks in, starts or ends a break, or clocks out, from the web or the mobile app.</summary>
public sealed record RecordPunchCommand : ICommand<AttPunchResultDto>, ITransactionalRequest
{
    /// <summary>Gets the punch, one of the punch kinds.</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets a value indicating whether the work mode must be sent.</summary>
    public bool RequireWorkMode { get; init; }

    /// <summary>Gets the work mode.</summary>
    public Optional<string?> WorkMode { get; init; }

    /// <summary>Gets the channel.</summary>
    public Optional<string?> Channel { get; init; }

    /// <summary>Gets the latitude read at the punch.</summary>
    public Optional<decimal?> Latitude { get; init; }

    /// <summary>Gets the longitude read at the punch.</summary>
    public Optional<decimal?> Longitude { get; init; }

    /// <summary>Gets the accuracy of the position in meters.</summary>
    public Optional<int?> AccuracyMeters { get; init; }

    /// <summary>Gets the name of the Wi-Fi network.</summary>
    public Optional<string?> WifiSsid { get; init; }

    /// <summary>Gets the site the client claims.</summary>
    public Optional<Guid?> SiteId { get; init; }

    /// <summary>Gets the badge, QR or NFC payload.</summary>
    public Optional<string?> BadgeOrDeviceIdentifier { get; init; }

    /// <summary>Gets the description of the device.</summary>
    public Optional<string?> DeviceInfo { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the address of the caller.</summary>
    public string? IpAddress { get; init; }
}

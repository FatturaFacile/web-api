// <copyright file="AttProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The labour regime of an employee.</summary>
public sealed record AttProfileDto
{
    /// <summary>Gets the labour law.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the recording mode.</summary>
    public string RecordingMode { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether the position may be read at the punch.</summary>
    public bool GeolocationEnabled { get; init; }

    /// <summary>Gets the instant the privacy notice was accepted.</summary>
    public string? GpsConsentAcceptedAt { get; init; }

    /// <summary>Gets the time zone.</summary>
    public string Timezone { get; init; } = string.Empty;
}

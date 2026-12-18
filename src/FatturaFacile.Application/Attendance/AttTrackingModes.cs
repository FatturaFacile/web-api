// <copyright file="AttTrackingModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.Attendance;

namespace FatturaFacile.Application.Attendance;

/// <summary>The tracking modes of the attendance profile and how they map to the recording mode of the working time profile.</summary>
public static class AttTrackingModes
{
    /// <summary>Every punch is recorded.</summary>
    public const string StandardDetailed = "standard_detailed";

    /// <summary>Only the total duration of the day is recorded.</summary>
    public const string SimplifiedDailyTotal = "simplified_daily_total";

    /// <summary>The recording is waived.</summary>
    public const string ExemptWaiver = "exempt_waiver";

    /// <summary>Gets the tracking modes.</summary>
    public static IReadOnlyList<string> All { get; } = [StandardDetailed, SimplifiedDailyTotal, ExemptWaiver];

    /// <summary>Maps a recording mode of the working time profile to the tracking mode.</summary>
    /// <param name="mode">The recording mode.</param>
    /// <returns>The tracking mode.</returns>
    public static string FromMode(string mode) => mode switch
    {
        TimeRecordingMode.Simplified => SimplifiedDailyTotal,
        TimeRecordingMode.Waived => ExemptWaiver,
        _ => StandardDetailed,
    };

    /// <summary>Maps a tracking mode to the recording mode of the working time profile.</summary>
    /// <param name="trackingMode">The tracking mode.</param>
    /// <returns>The recording mode.</returns>
    public static string ToMode(string trackingMode) => trackingMode switch
    {
        SimplifiedDailyTotal => TimeRecordingMode.Simplified,
        ExemptWaiver => TimeRecordingMode.Waived,
        _ => TimeRecordingMode.Detailed,
    };

    /// <summary>Maps a recording regime to the recording mode of the working time profile.</summary>
    /// <param name="regime">The recording regime, null for full recording.</param>
    /// <returns>The recording mode.</returns>
    public static string ModeOfRegime(string? regime) => regime switch
    {
        AttRecordingRegimes.SimplifiedArt73b => TimeRecordingMode.Simplified,
        AttRecordingRegimes.WaiverArt73a => TimeRecordingMode.Waived,
        _ => TimeRecordingMode.Detailed,
    };
}

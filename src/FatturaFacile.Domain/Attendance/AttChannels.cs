// <copyright file="AttChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Domain.Attendance;

/// <summary>The channels a punch arrives from.</summary>
public static class AttChannels
{
    /// <summary>The web client.</summary>
    public const string Web = "web";

    /// <summary>The mobile app.</summary>
    public const string MobileApp = "mobile_app";

    /// <summary>A kiosk tablet with badge, NFC or QR.</summary>
    public const string Kiosk = "kiosk_badge_nfc_qr";

    /// <summary>A hardware terminal.</summary>
    public const string Terminal = "hardware_terminal_api";

    /// <summary>An approved correction request.</summary>
    public const string Correction = "correction";

    /// <summary>Gets the channels an employee punches from.</summary>
    public static IReadOnlyList<string> Employee { get; } = [Web, MobileApp];

    /// <summary>Gets every channel.</summary>
    public static IReadOnlyList<string> All { get; } = [Web, MobileApp, Kiosk, Terminal, Correction];

    /// <summary>Maps a channel to the source of the clock event.</summary>
    /// <param name="channel">The channel.</param>
    /// <returns>The source.</returns>
    public static string ToSource(string channel) => channel switch
    {
        MobileApp => ClockSources.Mobile,
        Kiosk => ClockSources.Badge,
        Terminal => ClockSources.Terminal,
        Correction => ClockSources.Manual,
        _ => ClockSources.Web,
    };

    /// <summary>Maps the source of a clock event of the working time back to the channel.</summary>
    /// <param name="source">The source, one of the clock sources.</param>
    /// <returns>The channel, the web for an unknown source.</returns>
    public static string FromSource(string? source) => source switch
    {
        ClockSources.Mobile => MobileApp,
        ClockSources.Badge => Kiosk,
        ClockSources.Terminal => Terminal,
        ClockSources.Manual => Correction,
        _ => Web,
    };
}

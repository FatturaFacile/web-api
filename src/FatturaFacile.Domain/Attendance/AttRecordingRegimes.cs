// <copyright file="AttRecordingRegimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>The three ways OLL 1 lets an employer record working time (Swiss employees; Italy always records fully).</summary>
public static class AttRecordingRegimes
{
    /// <summary>Full recording (art. 73 OLL 1).</summary>
    public const string FullArt73 = "full_art_73";

    /// <summary>Simplified recording of the daily duration (art. 73b OLL 1).</summary>
    public const string SimplifiedArt73b = "simplified_art_73b";

    /// <summary>Waiver of the recording above CHF 120,000 and with high autonomy (art. 73a OLL 1).</summary>
    public const string WaiverArt73a = "waiver_art_73a";

    /// <summary>Gets the regimes.</summary>
    public static IReadOnlyList<string> All { get; } = [FullArt73, SimplifiedArt73b, WaiverArt73a];

    /// <summary>Maps the recording mode of the working time profile to the regime.</summary>
    /// <param name="jurisdiction">The labour regime, CH or IT.</param>
    /// <param name="mode">The recording mode of the working time profile (Detailed, Simplified or Waived).</param>
    /// <returns>The regime, null for Italy.</returns>
    public static string? FromMode(string jurisdiction, string mode)
    {
        return string.Equals(jurisdiction, AttJurisdictions.Switzerland, StringComparison.Ordinal)
            ? mode switch
            {
                "Simplified" => SimplifiedArt73b,
                "Waived" => WaiverArt73a,
                _ => FullArt73,
            }
            : null;
    }
}

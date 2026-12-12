// <copyright file="RmaEngineCarriers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// The carriers that can book a prepaid return waybill (Laravel "LocalReturnLabelGateway"): their codes and display names, the length of
/// their tracking numbers and the public tracking page.
/// </summary>
public static class RmaEngineCarriers
{
    /// <summary>Swiss Post.</summary>
    public const string SwissPost = "swiss_post";

    /// <summary>DHL.</summary>
    public const string Dhl = "dhl";

    /// <summary>BRT.</summary>
    public const string Brt = "brt";

    /// <summary>GLS.</summary>
    public const string Gls = "gls";

    /// <summary>The maximum length of a carrier code.</summary>
    public const int CodeMaxLength = 20;

    private static readonly Dictionary<string, string> Names = new(StringComparer.Ordinal)
    {
        [SwissPost] = "Swiss Post",
        [Dhl] = "DHL",
        [Brt] = "BRT",
        [Gls] = "GLS",
    };

    private static readonly Dictionary<string, int> Digits = new(StringComparer.Ordinal)
    {
        [SwissPost] = 16,
        [Dhl] = 10,
        [Brt] = 12,
        [Gls] = 11,
    };

    private static readonly Dictionary<string, string> Tracking = new(StringComparer.Ordinal)
    {
        [SwissPost] = "https://service.post.ch/ekp-web/external/parcel/tracking?formattedParcelCodes=",
        [Dhl] = "https://www.dhl.com/global-en/home/tracking.html?tracking-id=",
        [Brt] = "https://www.mybrt.it/it/mybrt/my-parcels/search?parcelNumber=",
        [Gls] = "https://gls-group.com/IT/it/ricerca-spedizioni?match=",
    };

    /// <summary>Gets the codes of the carriers.</summary>
    public static IReadOnlyList<string> All { get; } = [SwissPost, Dhl, Brt, Gls];

    /// <summary>
    /// Tells whether a code is a supported carrier.
    /// </summary>
    /// <param name="code">The carrier code.</param>
    /// <returns><see langword="true"/> for a supported carrier.</returns>
    public static bool IsSupported(string? code) => code is not null && Names.ContainsKey(code);

    /// <summary>
    /// Gets the display name of a carrier.
    /// </summary>
    /// <param name="code">The carrier code.</param>
    /// <returns>The name; the upper-case code for an unknown carrier.</returns>
    public static string NameOf(string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        return Names.TryGetValue(code, out var name) ? name : code.ToUpperInvariant();
    }

    /// <summary>
    /// Gets how many digits the tracking number of a carrier has.
    /// </summary>
    /// <param name="code">The carrier code.</param>
    /// <returns>The number of digits.</returns>
    public static int DigitsOf(string code) => Digits[code];

    /// <summary>
    /// Gets the public tracking page of a parcel.
    /// </summary>
    /// <param name="code">The carrier code.</param>
    /// <param name="trackingNumber">The tracking number.</param>
    /// <returns>The address of the tracking page.</returns>
    public static Uri TrackingUrl(string code, string trackingNumber) =>
        new(Tracking[code] + Uri.EscapeDataString(trackingNumber), UriKind.Absolute);
}

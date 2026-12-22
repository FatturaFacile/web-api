// <copyright file="CarrierTrackingUrl.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Builds public carrier tracking URLs from the carrier name and tracking number on a delivery note.
/// </summary>
public static class CarrierTrackingUrl
{
    private static readonly (string Keyword, string Template)[] Templates =
    [
        ("dhl", "https://www.dhl.com/global-en/home/tracking.html?tracking-id={number}"),
        ("ups", "https://www.ups.com/track?tracknum={number}"),
        ("fedex", "https://www.fedex.com/fedextrack/?trknbr={number}"),
        ("tnt", "https://www.tnt.com/express/en_gb/site/shipping-tools/tracking.html?searchType=con&cons={number}"),
        ("gls", "https://gls-group.com/IT/it/ricerca-spedizioni?match={number}"),
        ("brt", "https://www.brt.it/it/tracking-e-spedizioni?parcelNumberFrom={number}"),
        ("bartolini", "https://www.brt.it/it/tracking-e-spedizioni?parcelNumberFrom={number}"),
        ("dpd", "https://tracking.dpd.de/parcelstatus?query={number}"),
        ("swiss post", "https://service.post.ch/ekp-web/external/parcel/track?formattedParcelCodes={number}"),
        ("posta svizzera", "https://service.post.ch/ekp-web/external/parcel/track?formattedParcelCodes={number}"),
        ("die post", "https://service.post.ch/ekp-web/external/parcel/track?formattedParcelCodes={number}"),
    ];

    /// <summary>
    /// Resolves the public tracking URL for the specified carrier and tracking number.
    /// </summary>
    /// <param name="carrier">The carrier name.</param>
    /// <param name="trackingNumber">The tracking number.</param>
    /// <returns>The tracking URL, or <see langword="null"/> when unknown or incomplete.</returns>
    public static string? For(string? carrier, string? trackingNumber)
    {
        var number = trackingNumber?.Trim();
        if (string.IsNullOrWhiteSpace(carrier) || string.IsNullOrEmpty(number))
        {
            return null;
        }

        var lower = carrier.ToLowerInvariant();
        foreach (var (keyword, template) in Templates)
        {
            if (lower.Contains(keyword, StringComparison.Ordinal))
            {
                return template.Replace("{number}", Uri.EscapeDataString(number), StringComparison.Ordinal);
            }
        }

        return null;
    }
}

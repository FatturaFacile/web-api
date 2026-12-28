// <copyright file="TaxQuietanzaReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Reads the protocol number and payment date of a text or XML receipt; a binary PDF yields nothing.</summary>
public static partial class TaxQuietanzaReader
{
    [GeneratedRegex("<[^>]*>", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Tags { get; }

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Spaces { get; }

    [GeneratedRegex(@"protocollo(?: telematico)?\s*[:=\-]?\s*(?<protocol>[0-9]{10,}(?:/[0-9]+)?)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Protocol { get; }

    [GeneratedRegex(@"(?<day>\d{2})[/.\-](?<month>\d{2})[/.\-](?<year>\d{4})", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LocalDay { get; }

    [GeneratedRegex(@"\d{4}-\d{2}-\d{2}", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex IsoDay { get; }

    /// <summary>Reads a receipt.</summary>
    /// <param name="content">The bytes of the receipt.</param>
    /// <returns>The values found.</returns>
    public static (string? Protocol, DateOnly? PaidOn) Read(ReadOnlySpan<byte> content)
    {
        var text = Spaces.Replace(Tags.Replace(Encoding.UTF8.GetString(content), " "), " ");
        var protocol = Protocol.Match(text);
        DateOnly? paidOn = null;
        var local = LocalDay.Match(text);
        if (local.Success && TryDay($"{local.Groups["year"].Value}-{local.Groups["month"].Value}-{local.Groups["day"].Value}", out var day))
        {
            paidOn = day;
        }
        else if (IsoDay.Match(text) is { Success: true } iso && TryDay(iso.Value, out var isoDay))
        {
            paidOn = isoDay;
        }

        return (protocol.Success ? protocol.Groups["protocol"].Value : null, paidOn);
    }

    private static bool TryDay(string value, out DateOnly day) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out day);
}

// <copyright file="EpcDecoder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Numerics;
using FatturaFacile.Application.Wms.LoadUnits;

namespace FatturaFacile.Application.Wms.Scanning.Decoding;

/// <summary>
/// Decodes SGTIN-96 and SSCC-96 tags, in hexadecimal or as EPC URIs.
/// </summary>
public static class EpcDecoder
{
    private const int HeaderSgtin96 = 0x30;
    private const int HeaderSscc96 = 0x31;

    private static readonly (int PrefixBits, int PrefixDigits, int ItemBits, int ItemDigits)[] SgtinPartitions =
        [(40, 12, 4, 1), (37, 11, 7, 2), (34, 10, 10, 3), (30, 9, 14, 4), (27, 8, 17, 5), (24, 7, 20, 6), (20, 6, 24, 7)];

    private static readonly (int PrefixBits, int PrefixDigits, int SerialBits, int SerialDigits)[] SsccPartitions =
        [(40, 12, 18, 5), (37, 11, 21, 6), (34, 10, 24, 7), (30, 9, 28, 8), (27, 8, 31, 9), (24, 7, 34, 10), (20, 6, 38, 11)];

    /// <summary>Decodes a tag.</summary>
    /// <param name="text">The scanned text.</param>
    /// <returns>The content, or <see langword="null"/> when the text is not a supported tag.</returns>
    public static DecodedEpc? Decode(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var trimmed = text.Trim();
        return trimmed.StartsWith("urn:epc:", StringComparison.OrdinalIgnoreCase) ? FromUri(trimmed.ToLowerInvariant()) : FromHex(trimmed);
    }

    private static DecodedEpc? FromHex(string hex)
    {
        if (hex.Length != 24 || !hex.All(char.IsAsciiHexDigit))
        {
            return null;
        }

        var bits = string.Concat(hex.Select(c => Convert.ToString(Convert.ToInt32(c.ToString(), 16), 2).PadLeft(4, '0')));
        var header = (int)Number(bits, 0, 8);
        var filter = (int)Number(bits, 8, 3);
        var partition = (int)Number(bits, 11, 3);
        if (header is not (HeaderSgtin96 or HeaderSscc96) || partition >= SgtinPartitions.Length)
        {
            return null;
        }

        if (header == HeaderSgtin96)
        {
            var (prefixBits, prefixDigits, itemBits, itemDigits) = SgtinPartitions[partition];
            var prefix = Digits(bits, 14, prefixBits, prefixDigits);
            var item = Digits(bits, 14 + prefixBits, itemBits, itemDigits);
            var serial = Number(bits, 14 + prefixBits + itemBits, 38).ToString(CultureInfo.InvariantCulture);
            return new DecodedEpc("sgtin-96", WithCheckDigit(prefix, item), serial, Sscc: null, filter, $"urn:epc:id:sgtin:{prefix}.{item}.{serial}");
        }

        var (companyBits, companyDigits, serialBits, serialDigits) = SsccPartitions[partition];
        var company = Digits(bits, 14, companyBits, companyDigits);
        var reference = Digits(bits, 14 + companyBits, serialBits, serialDigits);
        return new DecodedEpc("sscc-96", Gtin: null, Serial: null, WithCheckDigit(company, reference), filter, $"urn:epc:id:sscc:{company}.{reference}");
    }

    private static DecodedEpc? FromUri(string uri)
    {
        var parts = uri.Split(':');
        if (parts.Length < 5)
        {
            return null;
        }

        var scheme = parts[3];
        var fields = parts[4].Split('.').ToList();
        int? filter = null;
        if ((string.Equals(scheme, "sgtin-96", StringComparison.Ordinal) && fields.Count == 4) || (string.Equals(scheme, "sscc-96", StringComparison.Ordinal) && fields.Count == 3))
        {
            filter = int.TryParse(fields[0], NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : null;
            fields.RemoveAt(0);
        }

        var sgtin = string.Equals(scheme, "sgtin", StringComparison.Ordinal) || string.Equals(scheme, "sgtin-96", StringComparison.Ordinal);
        var sscc = string.Equals(scheme, "sscc", StringComparison.Ordinal) || string.Equals(scheme, "sscc-96", StringComparison.Ordinal);
        return sgtin switch
        {
            _ when (!sgtin && !sscc) || !HasShape(fields, sgtin ? 3 : 2) => null,
            true => new DecodedEpc("sgtin-96", WithCheckDigit(fields[0], fields[1]), fields[2], Sscc: null, filter, uri),
            false => new DecodedEpc("sscc-96", Gtin: null, Serial: null, WithCheckDigit(fields[0], fields[1]), filter, uri),
        };
    }

    private static bool HasShape(List<string> fields, int count) =>
        fields.Count == count && fields[1].Length > 0 && (fields[0] + fields[1]).All(char.IsAsciiDigit);

    private static BigInteger Number(string bits, int start, int length)
    {
        var value = BigInteger.Zero;
        foreach (var bit in bits.AsSpan(start, length))
        {
            value = (value << 1) + (bit - '0');
        }

        return value;
    }

    private static string Digits(string bits, int start, int length, int width) =>
        Number(bits, start, length).ToString(CultureInfo.InvariantCulture).PadLeft(width, '0');

    /// <summary>Builds the number: the first digit of the reference is the indicator or extension digit before the company prefix.</summary>
    /// <param name="prefix">The company prefix.</param>
    /// <param name="reference">The item or serial reference.</param>
    /// <returns>The number with its check digit.</returns>
    private static string WithCheckDigit(string prefix, string reference)
    {
        var body = reference[0] + prefix + reference[1..];
        return body + (char)('0' + LoadUnitIdentifiers.CheckDigit(body));
    }
}

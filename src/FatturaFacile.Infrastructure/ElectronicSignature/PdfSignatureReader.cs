// <copyright file="PdfSignatureReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Application.ElectronicSignature;

namespace FatturaFacile.Infrastructure.ElectronicSignature;

/// <summary>
/// Finds the signatures of a PDF (PAdES): every "/ByteRange" names the two stretches of the file the signature covers and the nearby
/// "/Contents" holds the CMS message, which is checked against those bytes.
/// </summary>
public static partial class PdfSignatureReader
{
    [GeneratedRegex(@"/ByteRange\s*\[\s*(?<a>\d{1,12})\s+(?<b>\d{1,12})\s+(?<c>\d{1,12})\s+(?<d>\d{1,12})\s*\]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 5000)]
    private static partial Regex ByteRange { get; }

    [GeneratedRegex(@"/Contents\s*<(?<hex>[0-9A-Fa-f\s]*)>", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 5000)]
    private static partial Regex Contents { get; }

    /// <summary>Tells whether the bytes start like a PDF.</summary>
    /// <param name="bytes">The bytes of the file.</param>
    /// <returns>True when "%PDF-" appears in the first kilobyte.</returns>
    public static bool LooksLikePdf(ReadOnlySpan<byte> bytes) => bytes[..Math.Min(bytes.Length, 1024)].IndexOf("%PDF-"u8) >= 0;

    /// <summary>Reads the signatures of a PDF.</summary>
    /// <param name="pdf">The bytes of the file.</param>
    /// <param name="anchors">The trust anchors.</param>
    /// <param name="now">The current time.</param>
    /// <returns>The signatures, in the order they appear; empty when the file is not signed.</returns>
    public static IReadOnlyList<InspectedSignature> Read(byte[] pdf, TrustAnchorSet anchors, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(pdf);
        ArgumentNullException.ThrowIfNull(anchors);
        var text = Encoding.Latin1.GetString(pdf);
        var ranges = ByteRange.Matches(text).ToList();
        var contents = Contents.Matches(text).ToList();
        var signatures = new List<InspectedSignature>();
        for (var i = 0; i < ranges.Count; i++)
        {
            var previous = i == 0 ? -1 : ranges[i - 1].Index;
            var next = i == ranges.Count - 1 ? text.Length : ranges[i + 1].Index;
            var holder = contents.FirstOrDefault(c => c.Index > ranges[i].Index && c.Index < next)
                ?? contents.LastOrDefault(c => c.Index < ranges[i].Index && c.Index > previous);
            signatures.AddRange(ReadOne(pdf, ranges[i], holder, anchors, now));
        }

        return signatures;
    }

    private static InspectedSignature Broken(string message, TrustAnchorSet anchors, DateTime now) =>
        anchors.Describe(signer: null, [], signingTime: null, now, SignatureIntegrity.Invalid, message);

    private static IReadOnlyList<InspectedSignature> ReadOne(byte[] pdf, Match range, Match? holder, TrustAnchorSet anchors, DateTime now)
    {
        var numbers = new[] { "a", "b", "c", "d" }.Select(g => long.Parse(range.Groups[g].Value, CultureInfo.InvariantCulture)).ToArray();
        var (start, firstLength, secondStart, secondLength) = (numbers[0], numbers[1], numbers[2], numbers[3]);
        if (holder is null)
        {
            return [Broken("The signature has no contents.", anchors, now)];
        }

        if (start < 0 || secondStart < start + firstLength || secondStart + secondLength > pdf.Length)
        {
            return [Broken("The byte range of the signature is outside the file.", anchors, now)];
        }

        var hex = string.Concat(holder.Groups["hex"].Value.Where(c => !char.IsWhiteSpace(c)));
        if (hex.Length == 0 || hex.Length % 2 != 0)
        {
            return [Broken("The contents of the signature are empty or malformed.", anchors, now)];
        }

        var signed = new byte[firstLength + secondLength];
        Array.Copy(pdf, start, signed, 0, firstLength);
        Array.Copy(pdf, secondStart, signed, firstLength, secondLength);
        try
        {
            return CmsSignatureReader.Read(CmsSignatureReader.TrimDer(Convert.FromHexString(hex)), signed, anchors, now);
        }
        catch (CryptographicException exception)
        {
            return [Broken(exception.Message, anchors, now)];
        }
    }
}

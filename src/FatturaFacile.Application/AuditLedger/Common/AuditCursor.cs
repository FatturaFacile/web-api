// <copyright file="AuditCursor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// The opaque cursor of the search of the audit ledger: the base64url of the sequence the next page starts after.
/// </summary>
public static class AuditCursor
{
    /// <summary>
    /// The default size of a page of the search.
    /// </summary>
    public const int DefaultLimit = 50;

    /// <summary>
    /// The largest page of the search.
    /// </summary>
    public const int MaxLimit = 200;

    /// <summary>
    /// Encodes a sequence.
    /// </summary>
    /// <param name="sequence">The sequence.</param>
    /// <returns>The cursor.</returns>
    public static string Encode(long sequence) =>
        Convert.ToBase64String(Encoding.ASCII.GetBytes(sequence.ToString(CultureInfo.InvariantCulture))).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    /// <summary>
    /// Decodes a cursor.
    /// </summary>
    /// <param name="cursor">The cursor.</param>
    /// <returns>The sequence, or <see langword="null"/> for an empty or malformed cursor (the first page).</returns>
    public static long? Decode(string? cursor)
    {
        if (string.IsNullOrEmpty(cursor))
        {
            return null;
        }

        var padded = cursor.Replace('-', '+').Replace('_', '/');
        padded = padded.PadRight(padded.Length + ((4 - (padded.Length % 4)) % 4), '=');
        Span<byte> buffer = new byte[padded.Length];
        if (!Convert.TryFromBase64String(padded, buffer, out var written))
        {
            return null;
        }

        var text = Encoding.ASCII.GetString(buffer[..written]);
        return text.Length > 0 && text.All(char.IsAsciiDigit) && long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var sequence) ? sequence : null;
    }

    /// <summary>
    /// Reads a page size.
    /// </summary>
    /// <param name="text">The text sent by the client.</param>
    /// <param name="defaultLimit">The size when none was sent.</param>
    /// <param name="maxLimit">The largest size.</param>
    /// <returns>The size, between 1 and the maximum.</returns>
    public static int Limit(string? text, int defaultLimit, int maxLimit) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var limit) ? Math.Clamp(limit, 1, maxLimit) : defaultLimit;
}

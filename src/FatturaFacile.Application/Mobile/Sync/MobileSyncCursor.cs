// <copyright file="MobileSyncCursor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// The position of the delta sync after the last record of a page: the instant it was changed and its identifier. The text form is
/// opaque to the app (base64 of "ticks|id").
/// </summary>
/// <param name="UpdatedAt">When the last record was changed (UTC).</param>
/// <param name="Id">The last record.</param>
public sealed record MobileSyncCursor(DateTime UpdatedAt, Guid Id)
{
    /// <summary>Reads the text of a cursor.</summary>
    /// <param name="text">The cursor text.</param>
    /// <param name="cursor">The cursor.</param>
    /// <returns><see langword="true"/> when the text is a cursor this API issued.</returns>
    public static bool TryDecode(string? text, out MobileSyncCursor? cursor)
    {
        cursor = null;
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }

        Span<byte> buffer = new byte[text.Length];
        if (!Convert.TryFromBase64String(text, buffer, out var written))
        {
            return false;
        }

        var parts = Encoding.UTF8.GetString(buffer[..written]).Split('|');
        if (parts.Length != 2
            || !long.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var ticks)
            || ticks > DateTime.MaxValue.Ticks
            || !Guid.TryParseExact(parts[1], "D", out var id))
        {
            return false;
        }

        cursor = new MobileSyncCursor(new DateTime(ticks, DateTimeKind.Utc), id);
        return true;
    }

    /// <summary>Writes the cursor as the text the app hands back.</summary>
    /// <returns>The cursor text.</returns>
    public string Encode()
    {
        var text = UpdatedAt.Ticks.ToString(CultureInfo.InvariantCulture) + "|" + Id.ToString("D", CultureInfo.InvariantCulture);
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(text));
    }
}

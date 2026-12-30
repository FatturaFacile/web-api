// <copyright file="CalendarEventContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>What an event of a calendar says.</summary>
/// <param name="Summary">The title.</param>
/// <param name="Description">The text.</param>
/// <param name="Start">The start, in UTC.</param>
/// <param name="End">The end, in UTC; exclusive for all day events.</param>
/// <param name="AllDay">Whether it lasts whole days.</param>
/// <param name="ShowAs">How the time shows: busy, free or oof.</param>
public sealed record CalendarEventContent(string Summary, string Description, DateTime Start, DateTime End, bool AllDay, string ShowAs = "busy")
{
    /// <summary>Gets the fingerprint used to recognise the echo of an own write.</summary>
    /// <returns>The hexadecimal SHA-256.</returns>
    public string Hash()
    {
        const string format = "yyyy-MM-dd'T'HH:mm:ss";
        var text = JsonSerializer.Serialize(new object[]
        {
            Normalise(Summary),
            Normalise(Description),
            Start.ToString(format, System.Globalization.CultureInfo.InvariantCulture),
            End.ToString(format, System.Globalization.CultureInfo.InvariantCulture),
            AllDay,
        });
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    private static string Normalise(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Trim();
}

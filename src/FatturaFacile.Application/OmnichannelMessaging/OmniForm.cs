// <copyright file="OmniForm.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Reads an "application/x-www-form-urlencoded" body.</summary>
public static class OmniForm
{
    /// <summary>Splits the body into its fields.</summary>
    /// <param name="body">The body.</param>
    /// <returns>The fields; a repeated name keeps the last value.</returns>
    public static IReadOnlyDictionary<string, string> Parse(string body)
    {
        ArgumentNullException.ThrowIfNull(body);
        Dictionary<string, string> fields = [with(StringComparer.Ordinal)];
        foreach (var pair in body.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = pair.IndexOf('=', StringComparison.Ordinal);
            var name = separator < 0 ? pair : pair[..separator];
            var value = separator < 0 ? string.Empty : pair[(separator + 1)..];
            fields[Decode(name)] = Decode(value);
        }

        return fields;
    }

    private static string Decode(string value) => Uri.UnescapeDataString(value.Replace('+', ' '));
}

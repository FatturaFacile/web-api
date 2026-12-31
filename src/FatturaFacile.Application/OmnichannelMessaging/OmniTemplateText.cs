// <copyright file="OmniTemplateText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The {{n}} placeholders of a template body and its stored JSON.</summary>
public static partial class OmniTemplateText
{
    [GeneratedRegex(@"\{\{\s*(?<number>[0-9]+)\s*\}\}", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Placeholder { get; }

    /// <summary>Gets the placeholder numbers of a body, ascending and unique.</summary>
    /// <param name="body">The body.</param>
    /// <returns>The numbers.</returns>
    public static IReadOnlyList<int> Placeholders(string body) =>
        [.. Placeholder.Matches(body).Select(Number).Distinct().Order()];

    /// <summary>Whether the placeholders run from 1 without gaps (the Meta rule).</summary>
    /// <param name="body">The body.</param>
    /// <returns>True when they do.</returns>
    public static bool IsSequential(string body)
    {
        var numbers = Placeholders(body);
        return numbers.SequenceEqual(Enumerable.Range(1, numbers.Count));
    }

    /// <summary>Fills the placeholders; those without a value stay visible.</summary>
    /// <param name="body">The body.</param>
    /// <param name="values">The values by number.</param>
    /// <returns>The text.</returns>
    public static string Render(string body, IReadOnlyDictionary<string, string?>? values) =>
        Placeholder.Replace(body, m =>
        {
            var key = Number(m).ToString(CultureInfo.InvariantCulture);
            return values is not null && values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value) ? value : "{{" + key + "}}";
        });

    /// <summary>Stores a list as JSON.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items.</param>
    /// <returns>The JSON, or null when empty.</returns>
    public static string? Store<T>(IReadOnlyList<T>? items) => items is { Count: > 0 } ? JsonSerializer.Serialize(items) : null;

    /// <summary>Reads a stored list.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="json">The JSON.</param>
    /// <returns>The items.</returns>
    public static IReadOnlyList<T> Read<T>(string? json) => json is null ? [] : JsonSerializer.Deserialize<List<T>>(json) ?? [];

    private static int Number(Match match) =>
        int.TryParse(match.Groups["number"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : 0;
}

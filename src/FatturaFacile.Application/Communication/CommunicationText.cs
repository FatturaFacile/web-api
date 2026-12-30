// <copyright file="CommunicationText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Communication;

/// <summary>
/// The rules of plain texts with <c language="text">{{ name }}</c> placeholders: nothing else is interpreted, so a template can only
/// print the variables it is given.
/// </summary>
public static partial class CommunicationText
{
    /// <summary>The longest value of a variable once rendered.</summary>
    public const int MaxValueLength = 1000;

    private const int RegexTimeoutMilliseconds = 1000;

    [GeneratedRegex(@"\{\{\s*(?<name>[a-z][a-z0-9_.]*)\s*\}\}", RegexOptions.ExplicitCapture, RegexTimeoutMilliseconds)]
    private static partial Regex Placeholder { get; }

    /// <summary>Lists the placeholder names of some texts, without repeats.</summary>
    /// <param name="texts">The texts.</param>
    /// <returns>The names in order of appearance.</returns>
    public static IReadOnlyList<string> Placeholders(params string?[] texts) =>
        [.. texts.SelectMany(t => Placeholder.Matches(t ?? string.Empty).Select(m => m.Groups["name"].Value)).Distinct(StringComparer.Ordinal)];

    /// <summary>Tells whether a text holds braces that are not well-formed placeholders.</summary>
    /// <param name="text">The text.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    public static bool HasStrayBraces(string? text)
    {
        var rest = Placeholder.Replace(text ?? string.Empty, string.Empty);
        return rest.Contains("{{", StringComparison.Ordinal) || rest.Contains("}}", StringComparison.Ordinal);
    }

    /// <summary>Fills in a text; a placeholder without a variable stays as written.</summary>
    /// <param name="text">The text.</param>
    /// <param name="variables">The values.</param>
    /// <param name="singleLine">Whether line breaks of the values are flattened (subjects).</param>
    /// <returns>The filled text.</returns>
    public static string Fill(string text, IDictionary<string, string> variables, bool singleLine)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(variables);
        return Placeholder.Replace(text, match =>
        {
            if (!variables.TryGetValue(match.Groups["name"].Value, out var value))
            {
                return match.Value;
            }

            var cut = value.Length > MaxValueLength ? value[..MaxValueLength] : value;
            return singleLine ? string.Join(' ', cut.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)).Trim() : cut;
        });
    }

    /// <summary>Reads the sent variables as texts; members without a value are dropped.</summary>
    /// <param name="variables">The sent variables.</param>
    /// <returns>The values by name.</returns>
    public static IDictionary<string, string> Values(IReadOnlyDictionary<string, JsonElement>? variables) =>
        (variables ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal))
            .Where(p => p.Value.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined))
            .ToDictionary(p => p.Key, p => p.Value.ToString(), StringComparer.Ordinal);
}

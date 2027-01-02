// <copyright file="SignatureFormJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Api.ElectronicSignature;

/// <summary>
/// Turns the fields of a multipart form into the same JSON a JSON request would carry (PHP style: "recipients[0][email]",
/// "reminder_days[]"), so one reader serves both. Empty strings are null, like the Laravel middleware, and the fields that are
/// numbers or flags are typed.
/// </summary>
public static class SignatureFormJson
{
    private static readonly HashSet<string> Numbers =
    [
        with(StringComparer.Ordinal),
        "amount", "expiration_days", "reminder_days", "signing_order", "page", "x", "y", "width", "height", "min_amount",
    ];

    private static readonly HashSet<string> Flags = [with(StringComparer.Ordinal), "send", "is_sandbox", "is_active", "is_default"];

    private static readonly HashSet<string> TrueValues = [with(StringComparer.Ordinal), "1", "true", "on", "yes"];

    /// <summary>Builds the JSON of a form.</summary>
    /// <param name="form">The form.</param>
    /// <returns>The JSON object.</returns>
    public static JsonElement Build(IFormCollection form)
    {
        ArgumentNullException.ThrowIfNull(form);
        var root = new Node();
        foreach (var pair in form)
        {
            var segments = Segments(pair.Key);

            // A field repeated as "name[]" appends one item each time; any other repeated field keeps its last value.
            if (segments[^1].Length == 0)
            {
                foreach (var value in pair.Value)
                {
                    Insert(root, segments, value);
                }
            }
            else
            {
                Insert(root, segments, pair.Value.Count > 0 ? pair.Value[^1] : null);
            }
        }

        return JsonSerializer.SerializeToElement(root.ToJson());
    }

    private static string[] Segments(string key)
    {
        var open = key.IndexOf('[', StringComparison.Ordinal);
        if (open < 0)
        {
            return [key];
        }

        // A pair of empty brackets leaves an empty segment: the next item of a list.
        var parts = new List<string> { key[..open] };
        foreach (var piece in key[open..].Split(']', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            parts.Add(piece.TrimStart('['));
        }

        return [.. parts];
    }

    private static void Insert(Node root, string[] segments, string? value)
    {
        var node = root;
        for (var index = 0; index < segments.Length; index++)
        {
            var name = segments[index];
            if (name.Length == 0)
            {
                name = node.Children.Count.ToString(CultureInfo.InvariantCulture);
            }

            if (index == segments.Length - 1)
            {
                node.Children[name] = new Node { Leaf = Typed(segments[Math.Max(0, index - (segments[index].Length == 0 ? 1 : 0))], value) };
                return;
            }

            if (!node.Children.TryGetValue(name, out var child))
            {
                child = new Node();
                node.Children[name] = child;
            }

            node = child;
        }
    }

    private static JsonNode? Typed(string name, string? value) => string.IsNullOrEmpty(value) ? null : TypedValue(name, value);

    private static JsonNode? TypedValue(string name, string value) => name switch
    {
        _ when Numbers.Contains(name) && decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var number) => JsonValue.Create(number),
        _ when Flags.Contains(name) => JsonValue.Create(TrueValues.Contains(value)),
        _ => JsonValue.Create(value),
    };

    private sealed class Node
    {
        public JsonNode? Leaf { get; set; }

        public SortedDictionary<string, Node> Children { get; } = [with(new NaturalComparer())];

        public JsonNode? ToJson()
        {
            if (Children.Count == 0)
            {
                return Leaf;
            }

            if (Children.Keys.All(k => int.TryParse(k, NumberStyles.None, CultureInfo.InvariantCulture, out _)))
            {
                return new JsonArray([.. Children.Values.Select(c => c.ToJson())]);
            }

            var obj = new JsonObject();
            foreach (var (key, child) in Children)
            {
                obj[key] = child.ToJson();
            }

            return obj;
        }
    }

    private sealed class NaturalComparer : IComparer<string>
    {
        public int Compare(string? x, string? y) =>
            int.TryParse(x, NumberStyles.None, CultureInfo.InvariantCulture, out var a) && int.TryParse(y, NumberStyles.None, CultureInfo.InvariantCulture, out var b)
                ? a.CompareTo(b)
                : string.CompareOrdinal(x, y);
    }
}

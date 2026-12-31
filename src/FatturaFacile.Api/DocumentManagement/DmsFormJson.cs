// <copyright file="DmsFormJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Api.DocumentManagement;

/// <summary>Turns the fields of a multipart form into the nested JSON the field reader understands: "capture[rotation]" and "tag_ids[]" become an object and an array.</summary>
public static class DmsFormJson
{
    private const string Append = "[]";

    private static readonly string[] BooleanFields = ["allow_duplicate", "is_confidential", "auto_enhance", "client_corrected"];

    /// <summary>Converts the form.</summary>
    /// <param name="form">The form fields.</param>
    /// <returns>The JSON object.</returns>
    public static JsonElement ToJson(IFormCollection form)
    {
        ArgumentNullException.ThrowIfNull(form);
        var root = new Dictionary<string, object>(StringComparer.Ordinal);
        foreach (var (key, values) in form)
        {
            var segments = Segments(key);
            if (segments.Count == 0)
            {
                continue;
            }

            // A field repeated as "name[]" appends one item each time; any other repeated field is one comma separated value
            if (string.Equals(segments[^1], Append, StringComparison.Ordinal))
            {
                foreach (var value in values)
                {
                    Set(root, segments, 0, value ?? string.Empty);
                }
            }
            else
            {
                Set(root, segments, 0, values.ToString());
            }
        }

        return JsonSerializer.SerializeToElement(Convert(root, string.Empty));
    }

    /// <summary>Splits a field name such as "capture[corners][0][x]" or "tag_ids[]" into its segments.</summary>
    /// <param name="key">The field name.</param>
    /// <returns>The segments; an empty pair of brackets is the segment "[]".</returns>
    public static IReadOnlyList<string> Segments(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        var segments = new List<string>();
        var current = new StringBuilder();
        foreach (var character in key)
        {
            if (character is '[' or '.' or ']')
            {
                if (current.Length > 0)
                {
                    segments.Add(current.ToString());
                    _ = current.Clear();
                }
                else if (character == ']')
                {
                    segments.Add(Append);
                }
            }
            else
            {
                _ = current.Append(character);
            }
        }

        if (current.Length > 0)
        {
            segments.Add(current.ToString());
        }

        return segments;
    }

    private static Dictionary<string, object> NewMap() =>
#pragma warning disable IDE0028 // A comparer is needed; a collection expression cannot carry it.
        new(StringComparer.Ordinal);
#pragma warning restore IDE0028

    private static void Set(Dictionary<string, object> node, IReadOnlyList<string> segments, int index, string value)
    {
        var name = string.Equals(segments[index], Append, StringComparison.Ordinal)
            ? node.Count.ToString(CultureInfo.InvariantCulture)
            : segments[index];
        if (index == segments.Count - 1)
        {
            node[name] = value;
            return;
        }

        var map = node.TryGetValue(name, out var child) && child is Dictionary<string, object> existing
            ? existing
            : NewMap();
        node[name] = map;

        Set(map, segments, index + 1, value);
    }

    private static JsonNode? Convert(object node, string field)
    {
        if (node is string text)
        {
            return BooleanFields.Contains(field, StringComparer.Ordinal) && bool.TryParse(text, out var flag) ? JsonValue.Create(flag) : JsonValue.Create(text);
        }

        var map = (Dictionary<string, object>)node;
        if (map.Count > 0 && map.Keys.All(k => int.TryParse(k, NumberStyles.None, CultureInfo.InvariantCulture, out _)))
        {
            return new JsonArray([.. map.OrderBy(p => int.Parse(p.Key, CultureInfo.InvariantCulture)).Select(p => Convert(p.Value, field))]);
        }

        var result = new JsonObject();
        foreach (var (key, value) in map)
        {
            result[key] = Convert(value, key);
        }

        return result;
    }
}

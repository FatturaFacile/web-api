// <copyright file="FilterParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Checks the filters of a specification against the allow list and normalises their values.</summary>
/// <param name="dataset">The dataset.</param>
/// <param name="prefix">The prefix of the error keys.</param>
/// <param name="errors">The errors.</param>
internal sealed partial class FilterParser(SemanticDataset dataset, string prefix, SpecErrors errors)
{
    /// <summary>The most conditions of a list or of a tree.</summary>
    public const int MaxFilters = 20;

    /// <summary>The deepest nesting of a tree.</summary>
    public const int MaxDepth = 3;

    private const int MaxListValues = 100;

    private const int MaxTextLength = 200;

    private int _count;

    [GeneratedRegex(@"\A-?\d{1,18}(\.\d{1,6})?\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NumberPattern { get; }

    /// <summary>Reads the flat list of conditions.</summary>
    /// <param name="value">The list.</param>
    /// <returns>The conditions.</returns>
    public IReadOnlyList<SpecFilter> List(JsonElement? value)
    {
        var items = JsonShapes.Items(value);
        if (items is null || items.Count > MaxFilters)
        {
            errors.Add(prefix + "filters", $"Filters must be a list of at most {MaxFilters} items.");
            return [];
        }

        var filters = new List<SpecFilter>(items.Count);
        for (var index = 0; index < items.Count; index++)
        {
            if (Condition(items[index], string.Create(CultureInfo.InvariantCulture, $"{prefix}filters.{index}"), allowMeasures: true) is { } filter)
            {
                filters.Add(filter);
            }
        }

        return filters;
    }

    /// <summary>Reads the nested expression.</summary>
    /// <param name="value">The expression.</param>
    /// <returns>The expression; <see langword="null"/> when empty.</returns>
    public SpecFilter? Tree(JsonElement? value)
    {
        if (JsonShapes.IsEmpty(value))
        {
            return null;
        }

        var tree = Group(value, prefix + "filter_tree", 1);
        return tree?.Children is { Count: > 0 } ? tree : null;
    }

    private static bool IsAny(string value, params ReadOnlySpan<string> candidates) => candidates.Contains(value);

    private static string? Scalar(string type, JsonElement value)
    {
        var isFlag = string.Equals(type, SemanticFieldTypes.Boolean, StringComparison.Ordinal);
        string? text = null;
        if (value.ValueKind == JsonValueKind.String)
        {
            text = value.GetString();
        }
        else if (value.ValueKind == JsonValueKind.Number)
        {
            text = value.GetRawText();
        }
        else if (isFlag && value.ValueKind is JsonValueKind.True or JsonValueKind.False)
        {
            text = value.ValueKind == JsonValueKind.True ? "true" : "false";
        }

        return text is null ? null : Checked(type, text);
    }

    private static string? Checked(string type, string text)
    {
        return type switch
        {
            SemanticFieldTypes.Number => NumberPattern.IsMatch(text) ? text : null,
            SemanticFieldTypes.Date => DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _) ? text : null,
            SemanticFieldTypes.Boolean => text switch
            {
                "1" or "true" => "true",
                "0" or "false" => "false",
                _ => null,
            },
            _ => text.Length <= MaxTextLength && !text.Contains('\0', StringComparison.Ordinal) ? text : null,
        };
    }

    private static IReadOnlyList<string>? Values(string type, string op, JsonElement? value)
    {
        if (IsAny(op, "is_null", "not_null"))
        {
            return [];
        }

        if (value is not { } element)
        {
            return null;
        }

        if (!IsAny(op, "in", "not_in", "between"))
        {
            return Scalar(type, element) is { } single ? [single] : null;
        }

        if (element.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        var length = element.GetArrayLength();
        if (length == 0 || length > MaxListValues || (string.Equals(op, "between", StringComparison.Ordinal) && length != 2))
        {
            return null;
        }

        using var items = element.EnumerateArray();
        var values = items.Select(item => Scalar(type, item)).ToList();
        return values.Contains(null) ? null : [.. values.Select(v => v!)];
    }

    private SpecFilter? Condition(JsonElement filter, string path, bool allowMeasures)
    {
        var field = JsonShapes.Text(JsonShapes.Property(filter, "field"));
        var measure = field is null || !allowMeasures ? null : dataset.Measure(field);
        var dimension = field is null ? null : dataset.Dimension(field);
        if (measure is null && dimension is null)
        {
            errors.Add(path + ".field", "Unknown dimension or measure for this dataset.");
            return null;
        }

        var type = dimension?.Type ?? SemanticFieldTypes.Number;
        var allowed = measure is null ? SemanticFieldTypes.OperatorsOf(type) : SemanticFieldTypes.MeasureOperators;
        var op = JsonShapes.Text(JsonShapes.Property(filter, "operator"));
        if (op is null || !allowed.Contains(op, StringComparer.Ordinal))
        {
            errors.Add(path + ".operator", "Operator not allowed for this field.");
            return null;
        }

        if (Values(type, op, JsonShapes.Property(filter, "value")) is not { } values)
        {
            errors.Add(path + ".value", $"Invalid value for a {type} dimension and the operator {op}.");
            return null;
        }

        return new SpecFilter(field!, op, values);
    }

    private SpecFilter? Group(JsonElement? value, string path, int depth)
    {
        var declared = JsonShapes.Property(value, "logic");
        var logic = declared is null ? "and" : JsonShapes.Text(declared)?.ToLowerInvariant();
        var conditions = JsonShapes.Property(value, "conditions");
        var items = conditions is null ? null : JsonShapes.Items(conditions);
        if (logic is not ("and" or "or") || items is null || depth > MaxDepth)
        {
            errors.Add(path, $"The filter expression must be nested groups (and / or) of at most {MaxDepth} levels.");
            return null;
        }

        var children = new List<SpecFilter>(items.Count);
        for (var index = 0; index < items.Count; index++)
        {
            if (++_count > MaxFilters)
            {
                errors.Add(path, $"Filters must be a list of at most {MaxFilters} items.");
                break;
            }

            var node = items[index];
            var childPath = string.Create(CultureInfo.InvariantCulture, $"{path}.conditions.{index}");
            var parsed = JsonShapes.Property(node, "conditions") is null
                ? Condition(node, childPath, allowMeasures: false)
                : Group(node, childPath, depth + 1);
            if (parsed?.Children is not { Count: 0 } && parsed is not null)
            {
                children.Add(parsed);
            }
        }

        return new SpecFilter(string.Empty, string.Empty, [], logic, children);
    }
}

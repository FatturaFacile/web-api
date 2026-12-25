// <copyright file="PivotDefinitionParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>Reads the pivot part of a definition.</summary>
public static partial class PivotDefinitionParser
{
    /// <summary>The most formatting rules.</summary>
    public const int MaxRules = 20;

    /// <summary>Gets the chart types.</summary>
    public static IReadOnlyList<string> ChartTypes { get; } = ["bar", "stacked_bar", "line", "area", "pie", "donut", "combo"];

    /// <summary>Gets the formatting operators.</summary>
    public static IReadOnlyList<string> Operators { get; } = ["gt", "gte", "lt", "lte", "eq", "neq", "between"];

    /// <summary>Gets the background tokens.</summary>
    public static IReadOnlyList<string> Backgrounds { get; } = ["none", "red", "orange", "yellow", "green", "blue", "purple", "gray"];

    /// <summary>Gets the text tokens.</summary>
    public static IReadOnlyList<string> Texts { get; } = ["default", "white", "black", "red", "green", "blue"];

    [GeneratedRegex(@"\A[a-z][a-z0-9_]*(:[a-z]+)?\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TokenPattern { get; }

    [GeneratedRegex(@"\A-?\d{1,18}(\.\d{1,6})?\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NumberPattern { get; }

    /// <summary>Reads the groupings of a shelf.</summary>
    /// <param name="layout">The layout.</param>
    /// <param name="name">"rows" or "columns".</param>
    /// <param name="errors">The errors.</param>
    /// <returns>The tokens.</returns>
    public static IReadOnlyList<string> Shelf(JsonElement? layout, string name, SpecErrors errors)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(errors);
        var items = JsonShapes.Items(JsonShapes.Property(layout, name));
        var tokens = items?.Select(i => JsonShapes.Text(i)).ToList();
        if (tokens is null || tokens.Count > ReportSpecParser.MaxDimensions || !tokens.TrueForAll(t => t is not null && TokenPattern.IsMatch(t)))
        {
            errors.Add("pivot." + name, "The pivot layout is invalid: rows and columns are lists of dimensions.");
            return [];
        }

        return [.. tokens.Select(t => t!)];
    }

    /// <summary>Reads the formatting rules and the chart.</summary>
    /// <param name="formatting">The rules.</param>
    /// <param name="chart">The chart.</param>
    /// <param name="values">The keys of the values.</param>
    /// <param name="dimensions">The keys of the groupings.</param>
    /// <param name="errors">The errors.</param>
    /// <returns>The rules and the chart.</returns>
    public static (IReadOnlyList<FormattingRule> Formatting, ChartConfig Chart) Presentation(
        JsonElement? formatting,
        JsonElement? chart,
        IReadOnlyList<string> values,
        IReadOnlyList<string> dimensions,
        SpecErrors errors)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(dimensions);
        ArgumentNullException.ThrowIfNull(errors);
        var rules = new List<FormattingRule>();
        var items = JsonShapes.Items(formatting);
        if (items is null || items.Count > MaxRules)
        {
            errors.Add("conditional_formatting", "A conditional formatting rule is invalid.");
        }
        else
        {
            for (var index = 0; index < items.Count; index++)
            {
                if (ReadRule(items[index], values) is { } rule)
                {
                    rules.Add(rule);
                }
                else
                {
                    errors.Add(string.Create(CultureInfo.InvariantCulture, $"conditional_formatting.{index}"), "A conditional formatting rule is invalid.");
                }
            }
        }

        var config = ReadChart(chart, values, dimensions);
        if (config is null)
        {
            errors.Add("chart_config", "The chart configuration is invalid.");
        }

        return (rules, config ?? ChartConfig.None);
    }

    private static string? Number(JsonElement? value)
    {
        var text = value is { ValueKind: JsonValueKind.Number } number ? number.GetRawText() : JsonShapes.Text(value);
        return text is not null && NumberPattern.IsMatch(text) ? text : null;
    }

    private static FormattingRule? ReadRule(JsonElement source, IReadOnlyList<string> values)
    {
        var target = Named(source, "target", values, fallback: null);
        var op = Named(source, "operator", Operators, fallback: null);
        var value = Number(JsonShapes.Property(source, "value"));
        var second = Number(JsonShapes.Property(source, "value2"));
        var background = Named(source, "background", Backgrounds, "none");
        var text = Named(source, "text", Texts, "default");
        var bounded = second is not null || !string.Equals(op, "between", StringComparison.Ordinal);
        string?[] required = [target, op, value, background, text];
        return bounded && Array.TrueForAll(required, part => part is not null)
            ? new FormattingRule(target!, op!, value!, second, background!, text!)
            : null;
    }

    private static string? Named(JsonElement source, string name, IReadOnlyList<string> allowed, string? fallback)
    {
        var text = JsonShapes.Text(JsonShapes.Property(source, name)) ?? fallback;
        return text is not null && allowed.Contains(text, StringComparer.Ordinal) ? text : null;
    }

    private static bool Flag(JsonElement? source, string name, bool fallback)
    {
        var kind = JsonShapes.Property(source, name)?.ValueKind;
        return kind is JsonValueKind.True or JsonValueKind.False ? kind == JsonValueKind.True : fallback;
    }

    private static ChartConfig? ReadChart(JsonElement? source, IReadOnlyList<string> values, IReadOnlyList<string> dimensions)
    {
        if (JsonShapes.IsEmpty(source))
        {
            return ChartConfig.None;
        }

        var type = Named(source!.Value, "chartType", ChartTypes, "bar");
        var axis = JsonShapes.Text(JsonShapes.Property(source, "xAxis"));
        var series = JsonShapes.Items(JsonShapes.Property(source, "series"))?.Select(i => JsonShapes.Text(i)).ToList();
        var known = axis is null || dimensions.Contains(axis, StringComparer.Ordinal);
        var drawn = series?.TrueForAll(s => s is not null && values.Contains(s, StringComparer.Ordinal)) == true;
        bool[] checks = [source.Value.ValueKind == JsonValueKind.Object, type is not null, known, drawn];
        return Array.TrueForAll(checks, passed => passed)
            ? new ChartConfig(
                Flag(source, "enabled", fallback: false),
                type!,
                axis,
                [.. series!.Select(s => s!)],
                Flag(source, "showLegend", fallback: true),
                Flag(source, "showDataLabels", fallback: false))
            : null;
    }
}

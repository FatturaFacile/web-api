// <copyright file="SnapshotComparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Matches the rows of two results of one query by their dimension members.</summary>
public static class SnapshotComparer
{
    /// <summary>Compares two results as frozen (columns and rows).</summary>
    /// <param name="takenOn">The day of the snapshot.</param>
    /// <param name="snapshot">The frozen result.</param>
    /// <param name="current">The result of today.</param>
    /// <returns>The comparison.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The two results group differently.</exception>
    public static SnapshotComparisonDto Compare(DateOnly takenOn, JsonElement snapshot, JsonElement current)
    {
        var then = Columns(snapshot);
        var now = Columns(current);
        var dimensions = Dimensions(now);
        if (!dimensions.SequenceEqual(Dimensions(then)))
        {
            throw BiErrors.SnapshotDefinitionChanged();
        }

        var measures = now.Concat(then)
            .Where(c => string.Equals(c.Kind, ReportColumnDto.Measure, StringComparison.Ordinal))
            .DistinctBy(c => c.Key, StringComparer.Ordinal)
            .ToList();
        var keys = dimensions.ConvertAll(d => d.Key);
        var before = Index(snapshot, keys);
        var after = Index(current, keys);
        var rows = before.Keys.Concat(after.Keys.Where(k => !before.ContainsKey(k)))
            .Select(member => Row(keys, measures, Find(before, member), Find(after, member)))
            .ToList();
        List<BiQueryColumnDto> columns = [.. now.FindAll(c => string.Equals(c.Kind, ReportColumnDto.Dimension, StringComparison.Ordinal)), .. measures];
        return new SnapshotComparisonDto(takenOn, columns, rows);
    }

    private static List<BiQueryColumnDto> Columns(JsonElement result) =>
        result.GetProperty("columns").Deserialize<List<BiQueryColumnDto>>(SnapshotJson.Options)!;

    private static List<(string Key, string? Granularity)> Dimensions(List<BiQueryColumnDto> columns) =>
        [.. columns.Where(c => string.Equals(c.Kind, ReportColumnDto.Dimension, StringComparison.Ordinal)).Select(c => (c.Key, c.Granularity))];

    private static OrderedDictionary<string, JsonElement> Index(JsonElement result, List<string> dimensions)
    {
        var index = new OrderedDictionary<string, JsonElement>(StringComparer.Ordinal);
        var rows = result.GetProperty("rows");
        for (var position = 0; position < rows.GetArrayLength(); position++)
        {
            var row = rows[position];
            var member = JsonSerializer.Serialize(dimensions.Select(d => Cell(row, d)));
            _ = index.TryAdd(member, row);
        }

        return index;
    }

    /// <summary>A member found on one side only has no row on the other: not an empty element, which would throw and hide the other row.</summary>
    /// <param name="index">The rows by member.</param>
    /// <param name="member">The member.</param>
    /// <returns>The row, or <see langword="null"/> when the side has none.</returns>
    private static JsonElement? Find(OrderedDictionary<string, JsonElement> index, string member) =>
        index.TryGetValue(member, out var row) ? row : null;

    private static object? Cell(JsonElement? row, string key)
    {
        JsonElement value = default;
        _ = row?.TryGetProperty(key, out value);
        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Number => value.GetDecimal(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Undefined or JsonValueKind.Null or JsonValueKind.Object or JsonValueKind.Array => null,
            _ => null,
        };
    }

    private static IReadOnlyDictionary<string, object?> Row(
        List<string> dimensions,
        List<BiQueryColumnDto> measures,
        JsonElement? before,
        JsonElement? after)
    {
        var row = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var key in dimensions)
        {
            row[key] = Cell(after ?? before, key);
        }

        foreach (var measure in measures)
        {
            var (then, now) = (Cell(before, measure.Key), Cell(after, measure.Key));
            row[measure.Key] = new SnapshotFigureDto(then, now, Change(then, now));
        }

        return row;
    }

    /// <summary>Figures are decimal strings or, for counts, numbers; the change keeps the form and the decimals of its inputs.</summary>
    /// <param name="then">The figure of the snapshot.</param>
    /// <param name="now">The figure of today.</param>
    /// <returns>The change, or none.</returns>
    private static object? Change(object? then, object? now)
    {
        if (then is decimal before && now is decimal after)
        {
            return after - before;
        }

        if (then is string first && now is string second
            && decimal.TryParse(first, NumberStyles.Number, CultureInfo.InvariantCulture, out var left)
            && decimal.TryParse(second, NumberStyles.Number, CultureInfo.InvariantCulture, out var right))
        {
            var decimals = Math.Max(Decimals(first), Decimals(second));
            return (right - left).ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        }

        return null;
    }

    private static int Decimals(string figure)
    {
        var point = figure.IndexOf('.', StringComparison.Ordinal);
        return point < 0 ? 0 : figure.Length - point - 1;
    }
}

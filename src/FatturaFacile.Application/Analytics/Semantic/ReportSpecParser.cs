// <copyright file="ReportSpecParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Turns the JSON of a specification into a <see cref="ReportSpec"/>, refusing anything outside the allow list.</summary>
public static class ReportSpecParser
{
    /// <summary>The most groupings.</summary>
    public const int MaxDimensions = 4;

    /// <summary>The most measures.</summary>
    public const int MaxMeasures = 8;

    /// <summary>The most orderings.</summary>
    public const int MaxSort = 4;

    /// <summary>Gets the period presets.</summary>
    public static IReadOnlyList<string> Presets { get; } =
        ["month_to_date", "last_month", "quarter_to_date", "year_to_date", "last_30_days", "last_12_months"];

    /// <summary>Reads a specification.</summary>
    /// <param name="input">The JSON object.</param>
    /// <param name="dataset">The dataset, already restricted to what the caller sees.</param>
    /// <param name="prefix">The prefix of the error keys.</param>
    /// <param name="pivotTokens">The groupings of a pivot layout: they replace dimensions, sort and comparison.</param>
    /// <returns>The specification.</returns>
    /// <exception cref="Exceptions.RequestValidationException">When something is not allowed.</exception>
    public static ReportSpec Parse(JsonElement? input, SemanticDataset dataset, string prefix = "", IReadOnlyList<string>? pivotTokens = null)
    {
        ArgumentNullException.ThrowIfNull(dataset);
        var errors = new SpecErrors();
        var dimensions = pivotTokens is null
            ? Dimensions(JsonShapes.Items(JsonShapes.Property(input, "dimensions")), dataset, prefix, errors)
            : Dimensions([.. pivotTokens], dataset, prefix, errors);
        var measures = Measures(JsonShapes.Items(JsonShapes.Property(input, "measures")), dataset, prefix, errors);
        var parser = new FilterParser(dataset, prefix, errors);
        var filters = parser.List(JsonShapes.Property(input, "filters"));
        var tree = parser.Tree(JsonShapes.Property(input, "filter_tree"));
        var sort = pivotTokens is null ? Sort(JsonShapes.Property(input, "sort"), dimensions, measures, prefix, errors) : [];
        var limit = Limit(JsonShapes.Property(input, "limit"), prefix, errors);
        var period = Period(JsonShapes.Property(input, "period"), dataset, prefix, errors);
        var compare = pivotTokens is null ? Compare(JsonShapes.Property(input, "compare"), period, prefix, errors) : ReportSpec.CompareNone;
        errors.ThrowIfAny();
        return new ReportSpec(dimensions, measures, filters, tree, sort, limit, period, compare);
    }

    private static IReadOnlyList<SpecDimension> Dimensions(IReadOnlyList<JsonElement>? items, SemanticDataset dataset, string prefix, SpecErrors errors)
    {
        if (items is null)
        {
            errors.Add(prefix + "dimensions", $"Dimensions must be a list of at most {MaxDimensions} items.");
            return [];
        }

        return Dimensions(items.Select(i => JsonShapes.Text(i)).ToList(), dataset, prefix, errors);
    }

    private static List<SpecDimension> Dimensions(IReadOnlyList<string?> tokens, SemanticDataset dataset, string prefix, SpecErrors errors)
    {
        var result = new List<SpecDimension>();
        if (tokens.Count > MaxDimensions)
        {
            errors.Add(prefix + "dimensions", $"Dimensions must be a list of at most {MaxDimensions} items.");
            return result;
        }

        for (var index = 0; index < tokens.Count; index++)
        {
            var path = string.Create(CultureInfo.InvariantCulture, $"{prefix}dimensions.{index}");
            var parts = tokens[index]?.Split(':') ?? [];
            var dimension = parts.Length is 1 or 2 ? dataset.Dimension(parts[0]) : null;
            if (dimension is null)
            {
                errors.Add(path, "Unknown dimension for this dataset.");
                continue;
            }

            var isDate = string.Equals(dimension.Type, SemanticFieldTypes.Date, StringComparison.Ordinal);
            var granularity = parts.Length == 2 ? parts[1] : null;
            if (granularity is not null && (!isDate || !SemanticFieldTypes.Granularities.Contains(granularity, StringComparer.Ordinal)))
            {
                errors.Add(path, "Unknown granularity for this dimension.");
            }
            else if (result.Exists(d => string.Equals(d.Key, dimension.Key, StringComparison.Ordinal)))
            {
                errors.Add(path, $"The dimension [{dimension.Key}] is repeated.");
            }
            else
            {
                result.Add(new SpecDimension(dimension.Key, isDate ? granularity ?? "day" : null));
            }
        }

        return result;
    }

    private static List<string> Measures(IReadOnlyList<JsonElement>? items, SemanticDataset dataset, string prefix, SpecErrors errors)
    {
        var result = new List<string>();
        if (items is null || items.Count == 0 || items.Count > MaxMeasures)
        {
            errors.Add(prefix + "measures", $"Choose between 1 and {MaxMeasures} measures.");
            return result;
        }

        for (var index = 0; index < items.Count; index++)
        {
            var path = string.Create(CultureInfo.InvariantCulture, $"{prefix}measures.{index}");
            var key = JsonShapes.Text(items[index]);
            if (key is null || dataset.Measure(key) is null)
            {
                errors.Add(path, "Unknown measure for this dataset.");
            }
            else if (result.Contains(key, StringComparer.Ordinal))
            {
                errors.Add(path, $"The measure [{key}] is repeated.");
            }
            else
            {
                result.Add(key);
            }
        }

        return result;
    }

    private static List<SpecSort> Sort(
        JsonElement? value,
        IReadOnlyList<SpecDimension> dimensions,
        IReadOnlyList<string> measures,
        string prefix,
        SpecErrors errors)
    {
        var result = new List<SpecSort>();
        var items = JsonShapes.Items(value);
        if (items is null || items.Count > MaxSort)
        {
            errors.Add(prefix + "sort", $"Sort must be a list of at most {MaxSort} items.");
            return result;
        }

        for (var index = 0; index < items.Count; index++)
        {
            var path = string.Create(CultureInfo.InvariantCulture, $"{prefix}sort.{index}");
            var field = JsonShapes.Text(JsonShapes.Property(items[index], "field"));
            var direction = JsonShapes.Text(JsonShapes.Property(items[index], "direction"))?.ToLowerInvariant() ?? "asc";
            if (field is null || !dimensions.Select(d => d.Key).Concat(measures).Contains(field, StringComparer.Ordinal))
            {
                errors.Add(path + ".field", "Sort only by a chosen dimension or measure.");
            }
            else if (direction is not ("asc" or "desc"))
            {
                errors.Add(path + ".direction", "Direction is asc or desc.");
            }
            else if (result.Exists(s => string.Equals(s.Field, field, StringComparison.Ordinal)))
            {
                errors.Add(path + ".field", "The field is already used to sort.");
            }
            else
            {
                result.Add(new SpecSort(field, string.Equals(direction, "desc", StringComparison.Ordinal)));
            }
        }

        return result;
    }

    private static int? Limit(JsonElement? value, string prefix, SpecErrors errors)
    {
        if (JsonShapes.IsEmpty(value))
        {
            return null;
        }

        var text = value!.Value.ValueKind == JsonValueKind.String ? value.Value.GetString() : value.Value.GetRawText();
        if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var limit) && limit is >= 1 and <= ReportEngine.MaxRows)
        {
            return limit;
        }

        errors.Add(prefix + "limit", $"The top-N limit is a whole number between 1 and {ReportEngine.MaxRows}.");
        return null;
    }

    private static SpecPeriod? Period(JsonElement? value, SemanticDataset dataset, string prefix, SpecErrors errors)
    {
        if (JsonShapes.IsEmpty(value))
        {
            return null;
        }

        if (dataset.PeriodDimension is null)
        {
            errors.Add(prefix + "period", "This dataset describes today and has no period.");
            return null;
        }

        if (value!.Value.ValueKind != JsonValueKind.Object)
        {
            errors.Add(prefix + "period", "The period is an object with a preset, or with from and to.");
            return null;
        }

        if (JsonShapes.Property(value, "preset") is { } declared)
        {
            var preset = JsonShapes.Text(declared);
            if (preset is null || !Presets.Contains(preset, StringComparer.Ordinal))
            {
                errors.Add(prefix + "period.preset", "Unknown preset.");
                return null;
            }

            return new SpecPeriod(preset, From: null, To: null);
        }

        return Range(value, prefix, errors);
    }

    private static SpecPeriod? Range(JsonElement? value, string prefix, SpecErrors errors)
    {
        if (!TryDay(JsonShapes.Property(value, "from"), out var from) || !TryDay(JsonShapes.Property(value, "to"), out var to))
        {
            errors.Add(prefix + "period", "from and to are dates (Y-m-d).");
            return null;
        }

        if (from > to)
        {
            errors.Add(prefix + "period", "The start of the period is after its end.");
            return null;
        }

        if (to.DayNumber - from.DayNumber > ReportEngine.MaxPeriodDays)
        {
            errors.Add(prefix + "period", $"The period cannot be longer than {ReportEngine.MaxPeriodDays} days.");
            return null;
        }

        return new SpecPeriod(Preset: null, from, to);
    }

    private static bool TryDay(JsonElement? value, out DateOnly day) =>
        DateOnly.TryParseExact(JsonShapes.Text(value), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out day)
        && day.Year is >= 1900 and <= 2200;

    private static string Compare(JsonElement? value, SpecPeriod? period, string prefix, SpecErrors errors)
    {
        var compare = value is null ? ReportSpec.CompareNone : JsonShapes.Text(value);
        if (compare is not (ReportSpec.CompareNone or ReportSpec.ComparePreviousPeriod or ReportSpec.ComparePreviousYear))
        {
            errors.Add(prefix + "compare", "Unknown comparison.");
            return ReportSpec.CompareNone;
        }

        if (!string.Equals(compare, ReportSpec.CompareNone, StringComparison.Ordinal) && period is null)
        {
            errors.Add(prefix + "compare", "A comparison needs a dataset with a period and a period.");
        }

        return compare;
    }
}

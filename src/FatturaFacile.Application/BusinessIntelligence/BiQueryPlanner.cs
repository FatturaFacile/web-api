// <copyright file="BiQueryPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>
/// Checks a query against the semantic catalog: every dimension, measure, filter, sort and pivot entry must be a key the
/// dataset declares (or a calculated measure of the company). Nothing of the request becomes SQL or code.
/// </summary>
/// <param name="catalog">The semantic catalog.</param>
/// <param name="measures">The calculated measures.</param>
public sealed class BiQueryPlanner(SemanticCatalog catalog, IRepository<BiCalculatedMeasure> measures)
{
    /// <summary>Checks a query.</summary>
    /// <param name="definition">The query.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The plan.</returns>
    public Task<BiQueryPlan> BuildAsync(BiQueryDefinition definition, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return BuildCoreAsync(definition, cancellationToken);
    }

    private static List<SpecSort> Sorting(
        JsonElement? value,
        IReadOnlyList<string> allowed,
        SpecErrors errors)
    {
        var result = new List<SpecSort>();
        var items = JsonShapes.Items(value);
        if (items is null || items.Count > ReportSpecParser.MaxSort)
        {
            errors.Add("spec.sort", $"Sort must be a list of at most {ReportSpecParser.MaxSort} items.");
            return result;
        }

        for (var index = 0; index < items.Count; index++)
        {
            var path = string.Create(CultureInfo.InvariantCulture, $"spec.sort.{index}");
            var field = JsonShapes.Text(JsonShapes.Property(items[index], "field"));
            var direction = JsonShapes.Text(JsonShapes.Property(items[index], "direction"))?.ToLowerInvariant() ?? "asc";
            if (field is null || !allowed.Contains(field, StringComparer.Ordinal))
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

    /// <summary>
    /// The semantic parser wants at least one base measure and knows no calculated ones: it gets a copy of the
    /// specification without the sort, and with a measure of a formula when the query has calculated measures only.
    /// </summary>
    /// <param name="spec">The specification.</param>
    /// <param name="standIn">The measure to put in place of an empty list.</param>
    /// <returns>The copy.</returns>
    private static JsonElement ForParser(JsonElement spec, string? standIn)
    {
        var copy = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        using var properties = spec.EnumerateObject();
        foreach (var property in properties)
        {
            copy[property.Name] = property.Value;
        }

        _ = copy.Remove("sort");
        if (standIn is not null)
        {
            string[] measures = [standIn];
            copy["measures"] = JsonSerializer.SerializeToElement(measures);
        }

        return JsonSerializer.SerializeToElement(copy);
    }

    private static BiPivotLayout? Layout(JsonElement? pivot, ReportSpec spec, IReadOnlyList<string> values)
    {
        if (JsonShapes.IsEmpty(pivot))
        {
            return null;
        }

        var errors = new SpecErrors();
        if (pivot!.Value.ValueKind != JsonValueKind.Object)
        {
            errors.Add("pivot", "The pivot layout must be an object.");
            errors.ThrowIfAny();
        }

        var dimensions = spec.Dimensions.Select(d => d.Key).ToList();
        var used = new HashSet<string>(StringComparer.Ordinal);
        var rows = Shelf(pivot, "rows", dimensions, used, errors);
        var columns = Shelf(pivot, "columns", dimensions, used, errors);
        var shown = Shelf(pivot, "values", values, [with(StringComparer.Ordinal)], errors);
        errors.ThrowIfAny();
        var measures = shown.Count > 0 ? shown : values;
        return rows.Count + columns.Count == 0 ? null : new BiPivotLayout(rows, columns, measures);
    }

    private static List<string> Shelf(JsonElement? pivot, string name, IReadOnlyList<string> allowed, HashSet<string> used, SpecErrors errors)
    {
        var result = new List<string>();
        var items = JsonShapes.Items(JsonShapes.Property(pivot, name));
        if (items is null)
        {
            errors.Add("pivot." + name, "The pivot layout is invalid.");
            return result;
        }

        foreach (var item in items)
        {
            var key = JsonShapes.Text(item)?.Split(':')[0];
            if (key is null || !allowed.Contains(key, StringComparer.Ordinal) || !used.Add(key))
            {
                errors.Add("pivot." + name, "The pivot layout may only place each chosen dimension or measure once.");
                return result;
            }

            result.Add(key);
        }

        return result;
    }

    private async Task<BiQueryPlan> BuildCoreAsync(BiQueryDefinition definition, CancellationToken cancellationToken)
    {
        if (!catalog.Contains(definition.Dataset))
        {
            throw RequestValidationException.ForField("dataset", "The selected dataset is invalid.");
        }

        var (source, dataset) = await catalog.ReadableAsync(definition.Dataset, cancellationToken).ConfigureAwait(false);
        if (definition.Spec is not { ValueKind: JsonValueKind.Object } spec)
        {
            throw RequestValidationException.ForField("spec", "The spec field is required and must be an object.");
        }

        var calculated = await CalculatedAsync(source, dataset, definition.CalculatedMeasures ?? [], cancellationToken).ConfigureAwait(false);
        var references = calculated.SelectMany(m => BiFormulas.References(m.Formula)!).Distinct(StringComparer.Ordinal).ToList();
        var declared = JsonShapes.Items(JsonShapes.Property(spec, "measures"));
        var calculatedOnly = declared is { Count: 0 } && calculated.Count > 0;
        var parsed = ReportSpecParser.Parse(ForParser(spec, calculatedOnly ? references[0] : null), dataset, "spec.");
        var chosen = calculatedOnly ? Array.Empty<string>() : parsed.Measures;
        var values = chosen.Concat(calculated.Select(m => m.Key)).ToList();
        var errors = new SpecErrors();
        var sort = Sorting(JsonShapes.Property(spec, "sort"), [.. parsed.Dimensions.Select(d => d.Key), .. values], errors);
        errors.ThrowIfAny();
        var checkedSpec = parsed with { Measures = chosen, Sort = sort };
        return new BiQueryPlan(
            source,
            dataset,
            checkedSpec,
            calculated,
            [.. chosen.Concat(references).Distinct(StringComparer.Ordinal)],
            Layout(definition.Pivot, checkedSpec, values));
    }

    private async Task<List<BiCalculatedMeasure>> CalculatedAsync(
        ISemanticSource source,
        SemanticDataset dataset,
        IReadOnlyList<string> keys,
        CancellationToken cancellationToken)
    {
        var result = new List<BiCalculatedMeasure>(keys.Count);
        if (keys.Count == 0)
        {
            return result;
        }

        var key = dataset.Key;
        var found = await measures.ListAsync(m => m.Dataset == key, cancellationToken).ConfigureAwait(false);
        var errors = new SpecErrors();
        for (var index = 0; index < keys.Count; index++)
        {
            var path = string.Create(CultureInfo.InvariantCulture, $"calculated_measures.{index}");
            var measure = found.FirstOrDefault(m => string.Equals(m.Key, keys[index], StringComparison.Ordinal));
            if (measure is null || result.Contains(measure) || !BiFormulas.IsReadable(measure.Formula, source.Dataset))
            {
                errors.Add(path, "Unknown or repeated calculated measure for this dataset.");
                continue;
            }

            if (!BiFormulas.IsReadable(measure.Formula, dataset))
            {
                throw Analytics.AnalyticsErrors.DatasetForbidden();
            }

            result.Add(measure);
        }

        errors.ThrowIfAny();
        return result;
    }
}

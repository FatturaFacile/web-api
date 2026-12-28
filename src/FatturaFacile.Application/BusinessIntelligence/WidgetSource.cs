// <copyright file="WidgetSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Applies the source (a saved query or an own specification) and the configuration of a widget, checked against the caller's rights.</summary>
/// <param name="queries">The saved queries.</param>
/// <param name="access">The access rules.</param>
/// <param name="planner">The planner.</param>
/// <param name="catalog">The semantic catalog.</param>
public sealed class WidgetSource(IRepository<BiSavedQuery> queries, BiAccess access, BiQueryPlanner planner, SemanticCatalog catalog)
{
    /// <summary>Writes the sent source and configuration on the widget.</summary>
    /// <param name="widget">The widget.</param>
    /// <param name="input">The sent properties.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task ApplyAsync(BiDashboardWidget widget, WidgetInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(widget);
        ArgumentNullException.ThrowIfNull(input);
        return ApplyCoreAsync(widget, input, cancellationToken);
    }

    private static bool ChangesDefinition(WidgetInput input)
    {
        bool[] sent = [input.SavedQueryId.HasValue, input.Dataset.HasValue, input.Spec.HasValue, input.CalculatedMeasures.HasValue, input.Config.HasValue];
        return sent.Contains(value: true);
    }

    private static IReadOnlyList<string>? Keys(string? json) => json is null ? null : JsonSerializer.Deserialize<List<string>>(json);

    private static bool IsObject(JsonElement? value) => value is { ValueKind: JsonValueKind.Object };

    private static JsonElement? Parse(string? json)
    {
        if (json is null)
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static List<string> DrillPath(JsonElement? config) =>
        IsObject(config) && config!.Value.TryGetProperty("drill_path", out var path) && path.ValueKind == JsonValueKind.Array
            ? [.. Enumerable.Range(0, path.GetArrayLength()).Select(index => path[index].GetString()!)]
            : [];

    private static JsonElement? Pivot(JsonElement? config) =>
        IsObject(config) && config!.Value.TryGetProperty("pivot", out var pivot) && pivot.ValueKind != JsonValueKind.Null ? pivot : null;

    private static void CheckDrillPath(List<string> path, SemanticDataset dataset)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < path.Count; index++)
        {
            var dimension = dataset.Dimension(path[index]);
            if (dimension is null || string.Equals(dimension.Type, SemanticFieldTypes.Date, StringComparison.Ordinal) || !seen.Add(path[index]))
            {
                throw BiErrors.DrillPathInvalid(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"config.drill_path.{index}"));
            }
        }
    }

    private async Task ApplyCoreAsync(BiDashboardWidget widget, WidgetInput input, CancellationToken cancellationToken)
    {
        var chosenQuery = input.SavedQueryId.Value;
        var ownSource = input.Dataset.Value is not null || input.Spec.Value is not null;
        if (chosenQuery is not null && ownSource)
        {
            throw BiErrors.WidgetSourceConflict();
        }

        var savedQueryId = input.SavedQueryId.HasValue ? chosenQuery : widget.SavedQueryId;
        var dataset = input.Dataset.HasValue ? input.Dataset.Value : widget.Dataset;
        var spec = input.Spec.HasValue ? input.Spec.Value : Parse(widget.SpecJson);
        var keys = input.CalculatedMeasures.HasValue ? input.CalculatedMeasures.Value : Keys(widget.CalculatedMeasuresJson);
        if (ownSource)
        {
            savedQueryId = null;
        }

        var config = input.Config.HasValue ? input.Config.Value : Parse(widget.ConfigJson);
        var changed = ChangesDefinition(input);
        if (savedQueryId is { } queryId)
        {
            await UseQueryAsync(widget, queryId, config, changed, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            if (dataset is null || !IsObject(spec))
            {
                throw BiErrors.WidgetSourceRequired(dataset is null ? "dataset" : "spec");
            }

            widget.SavedQueryId = null;
            if (changed)
            {
                var plan = await planner.BuildAsync(new BiQueryDefinition(dataset, spec, keys, Pivot(config)), cancellationToken).ConfigureAwait(false);
                CheckDrillPath(DrillPath(config), plan.Dataset);
                widget.Dataset = plan.Dataset.Key;
                widget.SpecJson = plan.Spec.ToJson();
                widget.CalculatedMeasuresJson = JsonSerializer.Serialize(plan.Calculated.Select(m => m.Key));
            }
        }

        if (input.Config.HasValue)
        {
            var clean = new JsonObject();
            if (DrillPath(config) is { Count: > 0 } path)
            {
                clean["drill_path"] = new JsonArray([.. path.Select(key => (JsonNode?)JsonValue.Create(key))]);
            }

            if (Pivot(config) is { } pivot)
            {
                clean["pivot"] = JsonNode.Parse(pivot.GetRawText());
            }

            widget.ConfigJson = clean.Count == 0 ? null : clean.ToJsonString();
        }
    }

    private async Task UseQueryAsync(BiDashboardWidget widget, Guid queryId, JsonElement? config, bool changed, CancellationToken cancellationToken)
    {
        if (changed)
        {
            var query = await queries.GetByIdAsync(queryId, cancellationToken).ConfigureAwait(false)
                ?? throw RequestValidationException.ForField("saved_query_id", "The selected saved query is invalid.");

            // Somebody who edits the dashboard may keep a query the owner chose, but only picks queries they can open.
            if (widget.SavedQueryId != queryId)
            {
                _ = await access.RequireViewAsync(query, BiVocabulary.SavedQueryResource, cancellationToken).ConfigureAwait(false);
            }

            var path = DrillPath(config);
            if (path.Count > 0)
            {
                var (_, readable) = await catalog.ReadableAsync(query.Dataset, cancellationToken).ConfigureAwait(false);
                CheckDrillPath(path, readable);
            }
        }

        widget.SavedQueryId = queryId;
        widget.Dataset = null;
        widget.SpecJson = null;
        widget.CalculatedMeasuresJson = null;
    }
}

// <copyright file="WidgetDataReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Calculates the figures of a widget with the rights of the caller.</summary>
/// <param name="queries">The saved queries.</param>
/// <param name="catalog">The semantic catalog.</param>
/// <param name="runner">The query runner.</param>
public sealed class WidgetDataReader(IRepository<BiSavedQuery> queries, SemanticCatalog catalog, BiQueryRunner runner)
{
    /// <summary>The figures of a widget.</summary>
    /// <param name="dashboard">Its dashboard.</param>
    /// <param name="widget">The widget.</param>
    /// <param name="view">The choices of the viewer.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The figures.</returns>
    public Task<WidgetDataDto> ReadAsync(BiDashboard dashboard, BiDashboardWidget widget, BiViewRequest view, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dashboard);
        ArgumentNullException.ThrowIfNull(widget);
        ArgumentNullException.ThrowIfNull(view);
        return ReadCoreAsync(dashboard, widget, view, cancellationToken);
    }

    private static JsonElement? Parse(string? json)
    {
        if (json is null)
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static void CheckSteps(List<string> path, IReadOnlyList<BiDrillStep> steps)
    {
        if (steps.Count > 0 && steps.Count >= path.Count)
        {
            throw BiErrors.DrillPathInvalid("drill");
        }

        for (var index = 0; index < steps.Count; index++)
        {
            if (!string.Equals(steps[index].Dimension, path[index], StringComparison.Ordinal))
            {
                throw BiErrors.DrillPathInvalid(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"drill.{index}.dimension"));
            }
        }
    }

    private async Task<BiQueryDefinition> DefinitionAsync(BiDashboardWidget widget, CancellationToken cancellationToken)
    {
        if (widget.SavedQueryId is { } queryId)
        {
            var query = await queries.GetByIdAsync(queryId, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.SavedQueryNotFound();
            return SavedQueryContent.Read(query);
        }

        return new BiQueryDefinition(
            widget.Dataset ?? string.Empty,
            Parse(widget.SpecJson),
            widget.CalculatedMeasuresJson is { } keys ? JsonSerializer.Deserialize<List<string>>(keys) : [],
            Pivot: null);
    }

    private async Task<WidgetDataDto> ReadCoreAsync(BiDashboard dashboard, BiDashboardWidget widget, BiViewRequest view, CancellationToken cancellationToken)
    {
        var definition = await DefinitionAsync(widget, cancellationToken).ConfigureAwait(false);
        var config = Parse(widget.ConfigJson);
        if (config is { ValueKind: JsonValueKind.Object } settings && settings.TryGetProperty("pivot", out var layout))
        {
            definition = definition with { Pivot = layout };
        }

        var path = WidgetRules.DrillableTypes.Contains(widget.WidgetType, StringComparer.Ordinal)
            && config is { ValueKind: JsonValueKind.Object } value && value.TryGetProperty("drill_path", out var list)
                ? list.Deserialize<List<string>>() ?? []
                : [];
        CheckSteps(path, view.Drill);

        var (_, dataset) = await catalog.ReadableAsync(definition.Dataset, cancellationToken).ConfigureAwait(false);
        WidgetDrillDto? drill = null;
        if (definition.Spec is { ValueKind: JsonValueKind.Object } element)
        {
            var spec = JsonNode.Parse(element.GetRawText())!.AsObject();
            WidgetSpecOverlay.Filter(spec, dataset, Parse(dashboard.FiltersJson), view.Filters);
            if (path.Count > 0)
            {
                var level = view.Drill.Count;
                WidgetSpecOverlay.Drill(spec, path, view.Drill, definition.CalculatedMeasures ?? []);
                drill = new WidgetDrillDto(path, level, path[level], level + 1 < path.Count ? path[level + 1] : null);
                definition = definition with { Pivot = null };
            }

            definition = definition with { Spec = JsonSerializer.SerializeToElement(spec) };
        }

        var outcome = await runner.RunAsync(definition, cancellationToken).ConfigureAwait(false);
        return new WidgetDataDto(widget.Id, BiVocabulary.Ok, Error: null, outcome.Result, outcome.Pivot, drill);
    }
}

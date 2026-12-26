// <copyright file="CustomFieldLayouts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CustomFields;

/// <summary>The active fields of an entity and their form layout.</summary>
/// <param name="definitions">The definitions.</param>
/// <param name="layouts">The saved layouts.</param>
public sealed class CustomFieldLayouts(IRepository<CustomFieldDefinition> definitions, IRepository<CustomFormLayout> layouts)
{
    private const string DefaultTabLabel = "CUSTOM_FIELDS.UI.default_tab";
    private const string DefaultSectionLabel = "CUSTOM_FIELDS.UI.default_section";

    /// <summary>Writes a layout to store it.</summary>
    /// <param name="layout">The layout.</param>
    /// <returns>The JSON.</returns>
    public static string Write(CustomFieldLayoutDto layout) => JsonSerializer.Serialize(layout, JsonSerializerOptions.Web);

    /// <summary>Lists the active definitions of an entity in order.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The definitions.</returns>
    public async Task<IReadOnlyList<CustomFieldDefinition>> ActiveAsync(string entity, CancellationToken cancellationToken)
    {
        var rows = await definitions.ListAsync(d => d.EntityType == entity && d.IsActive, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(d => d.Position).ThenBy(d => d.CreatedAt).ThenBy(d => d.Id)];
    }

    /// <summary>
    /// Gets the saved layout, with the fields created since appended to its last section, or a single tab and section
    /// holding every field.
    /// </summary>
    /// <param name="entity">The entity.</param>
    /// <param name="active">The active definitions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The layout.</returns>
    public Task<CustomFieldLayoutDto> LayoutAsync(string entity, IReadOnlyList<CustomFieldDefinition> active, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(active);
        return LayoutCoreAsync(entity, active, cancellationToken);
    }

    private static CustomFieldLayoutDto WithUnplaced(CustomFieldLayoutDto layout, IReadOnlyList<string> keys)
    {
        var placed = layout.Tabs.SelectMany(t => t.Sections).SelectMany(s => s.Fields).ToHashSet(StringComparer.Ordinal);
        var missing = keys.Where(k => !placed.Contains(k)).ToList();
        if (missing.Count == 0 || layout.Tabs.Count == 0 || layout.Tabs[^1].Sections.Count == 0)
        {
            return layout;
        }

        var tab = layout.Tabs[^1];
        var section = tab.Sections[^1];
        var extended = section with { Fields = [.. section.Fields, .. missing] };
        return new CustomFieldLayoutDto([.. layout.Tabs.SkipLast(1), tab with { Sections = [.. tab.Sections.SkipLast(1), extended] }]);
    }

    private async Task<CustomFieldLayoutDto> LayoutCoreAsync(string entity, IReadOnlyList<CustomFieldDefinition> active, CancellationToken cancellationToken)
    {
        var rows = await layouts.ListAsync(l => l.EntityType == entity, cancellationToken).ConfigureAwait(false);
        List<string> keys = [.. active.Select(d => d.Key)];
        if (rows.Count > 0 && JsonSerializer.Deserialize<CustomFieldLayoutDto>(rows[0].LayoutJson, JsonSerializerOptions.Web) is { } saved)
        {
            return WithUnplaced(saved, keys);
        }

        var section = new CustomFieldLayoutSectionDto("general", DefaultSectionLabel, Collapsible: false, Collapsed: false, Columns: 2, keys);
        return new CustomFieldLayoutDto([new CustomFieldLayoutTabDto("main", DefaultTabLabel, [section])]);
    }
}

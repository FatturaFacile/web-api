// <copyright file="DashboardLayoutPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Dashboard.Widgets;
using FatturaFacile.Domain.Dashboard;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Finds the layout the current user saved and presents it, or the factory layout when nothing was saved.
/// </summary>
/// <param name="layouts">The saved layouts.</param>
/// <param name="registry">The widgets.</param>
/// <param name="currentUser">The current user.</param>
public sealed class DashboardLayoutPresenter(IRepository<DashboardLayout> layouts, WidgetRegistry registry, ICurrentUserService currentUser)
{
    /// <summary>Serializes placements for storage.</summary>
    /// <param name="placements">The placements.</param>
    /// <returns>The JSON array.</returns>
    public static string Serialize(IReadOnlyList<WidgetPlacementDto> placements) => JsonSerializer.Serialize(placements);

    /// <summary>Finds the default layout the current user saved.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked layout, or null.</returns>
    public async Task<DashboardLayout?> FindSavedAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? Guid.Empty;
        return (await layouts.ListAsync(l => l.UserId == userId && l.IsDefault, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
    }

    /// <summary>Presents a saved layout, or the factory layout for null.</summary>
    /// <param name="layout">The saved layout.</param>
    /// <returns>The layout.</returns>
    public DashboardLayoutDto Present(DashboardLayout? layout)
    {
        if (layout is null)
        {
            return new DashboardLayoutDto(Id: null, DashboardLayout.DefaultName, IsDefault: true, IsCustomized: false, registry.DefaultLayout(), UpdatedAt: null);
        }

        // Widgets that are no longer registered are left out.
        var placements = Parse(layout.WidgetsLayoutJson).Where(p => registry.Has(p.WidgetId)).ToList();
        return new DashboardLayoutDto(layout.Id, layout.Name, layout.IsDefault, IsCustomized: true, placements, layout.UpdatedAt);
    }

    private static IReadOnlyList<WidgetPlacementDto> Parse(string json)
    {
        try
        {
            var empty = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
            return [.. (JsonSerializer.Deserialize<List<WidgetPlacementDto>>(json) ?? []).Select(p => p with { Settings = p.Settings ?? empty })];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}

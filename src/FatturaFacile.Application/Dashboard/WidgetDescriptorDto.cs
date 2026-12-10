// <copyright file="WidgetDescriptorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// A widget a user can put on the dashboard.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Title">The translated title.</param>
/// <param name="Description">The translated description.</param>
/// <param name="Type">The kind of visual.</param>
/// <param name="DefaultDimensions">The default "w" and "h".</param>
/// <param name="ConfigurableOptions">The settings the widget accepts, by name.</param>
public sealed record WidgetDescriptorDto(
    string Id,
    string Title,
    string Description,
    string Type,
    IReadOnlyDictionary<string, int> DefaultDimensions,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, object?>> ConfigurableOptions);

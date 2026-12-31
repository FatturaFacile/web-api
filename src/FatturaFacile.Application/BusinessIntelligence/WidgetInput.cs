// <copyright file="WidgetInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The sent properties of a widget.</summary>
/// <param name="Title">The title.</param>
/// <param name="WidgetType">The widget type.</param>
/// <param name="SavedQueryId">The saved query to draw.</param>
/// <param name="Dataset">The dataset of an own specification.</param>
/// <param name="Spec">The own specification.</param>
/// <param name="CalculatedMeasures">The calculated measure keys.</param>
/// <param name="Config">The drill path and pivot layout.</param>
/// <param name="Layout">The rectangle.</param>
public sealed record WidgetInput(
    Optional<string?> Title,
    Optional<string?> WidgetType,
    Optional<Guid?> SavedQueryId,
    Optional<string?> Dataset,
    Optional<JsonElement?> Spec,
    Optional<IReadOnlyList<string>?> CalculatedMeasures,
    Optional<JsonElement?> Config,
    Optional<WidgetLayoutInput?> Layout);

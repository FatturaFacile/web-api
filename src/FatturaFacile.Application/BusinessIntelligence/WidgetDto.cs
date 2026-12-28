// <copyright file="WidgetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A widget with its place on the grid.</summary>
public sealed record WidgetDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the dashboard.</summary>
    public Guid DashboardId { get; init; }

    /// <summary>Gets the saved query it draws.</summary>
    public Guid? SavedQueryId { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the widget type.</summary>
    public string WidgetType { get; init; } = string.Empty;

    /// <summary>Gets the dataset of its own specification.</summary>
    public string? Dataset { get; init; }

    /// <summary>Gets its own specification.</summary>
    [JsonConverter(typeof(RawJsonStringConverter))]
    public string? Spec { get; init; }

    /// <summary>Gets the calculated measure keys.</summary>
    [JsonConverter(typeof(RawJsonStringConverter))]
    public string CalculatedMeasures { get; init; } = "[]";

    /// <summary>Gets the configuration.</summary>
    [JsonConverter(typeof(RawJsonStringConverter))]
    public string Config { get; init; } = "{}";

    /// <summary>Gets the rectangle.</summary>
    public WidgetLayoutDto Layout { get; init; } = new(0, 0, 1, 1);
}

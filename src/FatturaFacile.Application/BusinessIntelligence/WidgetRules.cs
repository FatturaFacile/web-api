// <copyright file="WidgetRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The fixed vocabulary of dashboard widgets.</summary>
public static class WidgetRules
{
    /// <summary>The pattern of a dataset key.</summary>
    public const string DatasetPattern = @"\A[a-z][a-z0-9_]{0,39}\z";

    /// <summary>The most levels of a drill path.</summary>
    public const int MaxDrill = 6;

    /// <summary>The longest dimension key.</summary>
    public const int MaxKeyLength = 41;

    /// <summary>The width of a widget added without one.</summary>
    public const int DefaultWidth = 6;

    /// <summary>The height of a widget added without one.</summary>
    public const int DefaultHeight = 4;

    /// <summary>Gets the widget types.</summary>
    public static IReadOnlyList<string> Types { get; } = ["kpi", "table", "bar", "line", "pie", "pivot"];

    /// <summary>Gets the widget types a viewer can drill into.</summary>
    public static IReadOnlyList<string> DrillableTypes { get; } = ["table", "bar", "line", "pie"];
}

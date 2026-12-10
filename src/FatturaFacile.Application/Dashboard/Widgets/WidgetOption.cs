// <copyright file="WidgetOption.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// A setting a user can change on a widget: either one of a list of values or an integer in a range.
/// </summary>
/// <param name="Name">The name of the setting.</param>
/// <param name="Type">The kind of setting, see <see cref="Kinds"/>.</param>
/// <param name="Default">The default value (a string for an enumeration, an integer otherwise).</param>
public sealed record WidgetOption(string Name, string Type, object Default)
{
    /// <summary>The settings are one of a list of values.</summary>
    public const string EnumType = "enum";

    /// <summary>The setting is an integer in a range.</summary>
    public const string IntegerType = "integer";

    /// <summary>Gets the kinds of setting.</summary>
    public static IReadOnlyList<string> Kinds { get; } = [EnumType, IntegerType];

    /// <summary>Gets the smallest integer.</summary>
    public int Min { get; init; }

    /// <summary>Gets the largest integer.</summary>
    public int Max { get; init; }

    /// <summary>Gets the allowed values of an enumeration.</summary>
    public IReadOnlyList<string> Values { get; init; } = [];

    /// <summary>Creates an enumeration setting.</summary>
    /// <param name="name">The name.</param>
    /// <param name="values">The allowed values.</param>
    /// <param name="defaultValue">The default value.</param>
    /// <returns>The setting.</returns>
    public static WidgetOption OneOf(string name, IReadOnlyList<string> values, string defaultValue) =>
        new(name, EnumType, defaultValue) { Values = values };

    /// <summary>Creates an integer setting.</summary>
    /// <param name="name">The name.</param>
    /// <param name="min">The smallest value.</param>
    /// <param name="max">The largest value.</param>
    /// <param name="defaultValue">The default value.</param>
    /// <returns>The setting.</returns>
    public static WidgetOption Number(string name, int min, int max, int defaultValue) =>
        new(name, IntegerType, defaultValue) { Min = min, Max = max };

    /// <summary>Describes the setting like the dashboard clients expect it.</summary>
    /// <returns>The properties of the setting.</returns>
    public IReadOnlyDictionary<string, object?> Describe() =>
        string.Equals(Type, EnumType, StringComparison.Ordinal)
            ? new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = Type, ["values"] = Values, ["default"] = Default }
            : new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = Type, ["min"] = Min, ["max"] = Max, ["default"] = Default };
}

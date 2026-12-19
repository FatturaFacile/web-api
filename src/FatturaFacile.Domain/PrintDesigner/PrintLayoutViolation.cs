// <copyright file="PrintLayoutViolation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>
/// A rule a layout breaks. The code is stable and translated by the client (PRINTD.VIOLATION.code) and by the API. Positions are
/// millimetres from the top-left corner of the page.
/// </summary>
public sealed record PrintLayoutViolation
{
    /// <summary>The severity of a violation that blocks the save.</summary>
    public const string ErrorSeverity = "error";

    /// <summary>The severity of a violation that only warns.</summary>
    public const string WarningSeverity = "warning";

    /// <summary>Initializes a new instance of the <see cref="PrintLayoutViolation"/> class.</summary>
    /// <param name="code">The stable code.</param>
    /// <param name="severity">The severity.</param>
    /// <param name="parameters">The values of the message.</param>
    /// <param name="elementId">The element the violation is about.</param>
    /// <param name="zone">The protected zone the violation is about.</param>
    public PrintLayoutViolation(string code, string severity, IReadOnlyDictionary<string, object?>? parameters = null, string? elementId = null, string? zone = null)
    {
        Code = code;
        Severity = severity;
        Parameters = parameters ?? new Dictionary<string, object?>(StringComparer.Ordinal);
        ElementId = elementId;
        Zone = zone;
    }

    /// <summary>Gets the stable code.</summary>
    public string Code { get; }

    /// <summary>Gets the severity.</summary>
    public string Severity { get; }

    /// <summary>Gets the values of the message.</summary>
    public IReadOnlyDictionary<string, object?> Parameters { get; private init; }

    /// <summary>Gets the element the violation is about.</summary>
    public string? ElementId { get; }

    /// <summary>Gets the protected zone the violation is about.</summary>
    public string? Zone { get; }

    /// <summary>Gets the left edge of the offending box.</summary>
    public double? X { get; private init; }

    /// <summary>Gets the top of the offending box.</summary>
    public double? Y { get; private init; }

    /// <summary>Gets the width of the offending box.</summary>
    public double? Width { get; private init; }

    /// <summary>Gets the height of the offending box.</summary>
    public double? Height { get; private init; }

    /// <summary>Gets the bottom edge of the offending box.</summary>
    public double? Bottom { get; private init; }

    /// <summary>Gets the limit the box crosses.</summary>
    public double? Limit { get; private init; }

    /// <summary>Gets a value indicating whether the violation blocks the save.</summary>
    public bool IsError => string.Equals(Severity, ErrorSeverity, StringComparison.Ordinal);

    /// <summary>Creates a violation that blocks the save.</summary>
    /// <param name="code">The code.</param>
    /// <param name="parameters">The values of the message, as name and value pairs.</param>
    /// <returns>The violation.</returns>
    public static PrintLayoutViolation Error(string code, params (string Name, object? Value)[] parameters) => For(code, ErrorSeverity, elementId: null, zone: null, parameters);

    /// <summary>Creates a violation that blocks the save, about an element.</summary>
    /// <param name="code">The code.</param>
    /// <param name="elementId">The element.</param>
    /// <param name="parameters">The values of the message, as name and value pairs.</param>
    /// <returns>The violation.</returns>
    public static PrintLayoutViolation ErrorOn(string code, string elementId, params (string Name, object? Value)[] parameters) => For(code, ErrorSeverity, elementId, zone: null, parameters);

    /// <summary>Creates a violation that blocks the save, about an element in a protected zone.</summary>
    /// <param name="code">The code.</param>
    /// <param name="elementId">The element.</param>
    /// <param name="zone">The zone.</param>
    /// <param name="parameters">The values of the message, as name and value pairs.</param>
    /// <returns>The violation.</returns>
    public static PrintLayoutViolation ErrorIn(string code, string elementId, string zone, params (string Name, object? Value)[] parameters) => For(code, ErrorSeverity, elementId, zone, parameters);

    /// <summary>Creates a violation that blocks the save, about a protected zone.</summary>
    /// <param name="code">The code.</param>
    /// <param name="zone">The zone.</param>
    /// <param name="parameters">The values of the message, as name and value pairs.</param>
    /// <returns>The violation.</returns>
    public static PrintLayoutViolation ErrorInZone(string code, string zone, params (string Name, object? Value)[] parameters) => For(code, ErrorSeverity, elementId: null, zone, parameters);

    /// <summary>Creates a violation that only warns, about an element in a protected zone.</summary>
    /// <param name="code">The code.</param>
    /// <param name="elementId">The element.</param>
    /// <param name="zone">The zone.</param>
    /// <param name="parameters">The values of the message, as name and value pairs.</param>
    /// <returns>The violation.</returns>
    public static PrintLayoutViolation WarningIn(string code, string elementId, string zone, params (string Name, object? Value)[] parameters) => For(code, WarningSeverity, elementId, zone, parameters);

    /// <summary>Gets the same violation located on the page.</summary>
    /// <param name="x">The left edge.</param>
    /// <param name="y">The top edge.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <param name="limit">The limit the box crosses.</param>
    /// <returns>The located violation.</returns>
    public PrintLayoutViolation At(double x, double y, double width, double height, double? limit = null)
    {
        var bottom = Round(y + height);
        var merged = new Dictionary<string, object?>(Parameters, StringComparer.Ordinal);
        _ = merged.TryAdd("x", Round(x));
        _ = merged.TryAdd("y", Round(y));
        _ = merged.TryAdd("width", Round(width));
        _ = merged.TryAdd("height", Round(height));
        _ = merged.TryAdd("bottom", bottom);
        if (limit is { } edge)
        {
            _ = merged.TryAdd("limit", Round(edge));
        }

        return this with
        {
            Parameters = merged,
            X = Round(x),
            Y = Round(y),
            Width = Round(width),
            Height = Round(height),
            Bottom = bottom,
            Limit = limit.HasValue ? Round(limit.Value) : null,
        };
    }

    /// <summary>Gets the values of the message as text: the scalar parameters only.</summary>
    /// <returns>The values by name.</returns>
    public IReadOnlyDictionary<string, object?> MessageValues() => Parameters
        .Where(pair => IsScalar(pair.Value))
        .ToDictionary(pair => pair.Key, pair => (object?)Format(pair.Value), StringComparer.Ordinal);

    private static PrintLayoutViolation For(string code, string severity, string? elementId, string? zone, (string Name, object? Value)[] parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        var values = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var (name, value) in parameters)
        {
            values[name] = value;
        }

        return new PrintLayoutViolation(code, severity, values, elementId, zone);
    }

    private static bool IsScalar(object? value) => value is IConvertible;

    private static double Round(double value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static string Format(object? value) => value switch
    {
        bool flag => flag ? "1" : string.Empty,
        double number => number.ToString("0.##", CultureInfo.InvariantCulture),
        IConvertible convertible => convertible.ToString(CultureInfo.InvariantCulture),
        _ => string.Empty,
    };
}

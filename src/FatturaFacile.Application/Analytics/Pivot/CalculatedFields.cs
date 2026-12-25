// <copyright file="CalculatedFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>Reads the calculated measures of a definition.</summary>
public static partial class CalculatedFields
{
    /// <summary>The most calculated measures.</summary>
    public const int MaxFields = 10;

    private const int MaxLabelLength = 120;

    /// <summary>Gets the formats.</summary>
    public static IReadOnlyList<string> Formats { get; } = ["currency", "number", "percentage", "integer"];

    [GeneratedRegex(@"\A[a-z][a-z0-9_]{0,40}\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex KeyPattern { get; }

    /// <summary>Checks the calculated measures; each one may read the measures and the fields before it.</summary>
    /// <param name="value">The list.</param>
    /// <param name="measures">The chosen measures.</param>
    /// <param name="reserved">Keys that are taken.</param>
    /// <param name="errors">The errors.</param>
    /// <returns>The fields.</returns>
    public static IReadOnlyList<CalculatedField> Parse(
        JsonElement? value,
        IReadOnlyList<string> measures,
        IReadOnlyList<string> reserved,
        SpecErrors errors)
    {
        ArgumentNullException.ThrowIfNull(measures);
        ArgumentNullException.ThrowIfNull(reserved);
        ArgumentNullException.ThrowIfNull(errors);
        var items = JsonShapes.Items(value);
        if (items is null || items.Count > MaxFields)
        {
            errors.Add("calculated_fields", $"Calculated fields must be a list of at most {MaxFields} items.");
            return [];
        }

        var available = new List<string>(measures);
        var fields = new List<CalculatedField>(items.Count);
        for (var index = 0; index < items.Count; index++)
        {
            var path = string.Create(CultureInfo.InvariantCulture, $"calculated_fields.{index}");
            var key = JsonShapes.Text(JsonShapes.Property(items[index], "key"));
            var formula = JsonShapes.Text(JsonShapes.Property(items[index], "formula"));
            var format = JsonShapes.Text(JsonShapes.Property(items[index], "format")) ?? "number";
            var label = JsonShapes.Text(JsonShapes.Property(items[index], "label")) ?? key;
            if (key is null || !KeyPattern.IsMatch(key) || available.Contains(key, StringComparer.Ordinal) || reserved.Contains(key, StringComparer.Ordinal))
            {
                errors.Add(path + ".key", "The key is invalid or already used.");
            }
            else if (!Formats.Contains(format, StringComparer.Ordinal))
            {
                errors.Add(path + ".format", "The format is invalid.");
            }
            else if (Problem(formula, available) is { } problem)
            {
                errors.Add(path + ".formula", problem);
            }
            else
            {
                fields.Add(new CalculatedField(key, label!.Length > MaxLabelLength ? label[..MaxLabelLength] : label, formula!, format));
                available.Add(key);
            }
        }

        return fields;
    }

    private static string? Problem(string? formula, List<string> available)
    {
        if (formula is null)
        {
            return "The formula is required.";
        }

        try
        {
            var unknown = FormulaParser.References(FormulaParser.Parse(formula)).FirstOrDefault(r => !available.Contains(r, StringComparer.Ordinal));
            return unknown is null ? null : $"Unknown measure \"{unknown}\".";
        }
        catch (FormatException exception)
        {
            return exception.Message;
        }
    }
}

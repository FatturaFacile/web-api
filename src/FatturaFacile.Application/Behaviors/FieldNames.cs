// <copyright file="FieldNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Behaviors;

/// <summary>
/// Converts validation property paths to the snake_case field names of the JSON contract.
/// </summary>
public static class FieldNames
{
    /// <summary>
    /// Converts a property path to snake_case, segment by segment, keeping the indexers:
    /// "Lines[0].UnitPrice" becomes "lines[0].unit_price". In a path that already starts in the contract form, a segment
    /// without lowercase letters is a key of the request and is kept as sent ("settings.statuses.DONE").
    /// </summary>
    /// <param name="propertyPath">The property path.</param>
    /// <returns>The snake_case field name.</returns>
    public static string ToSnakeCase(string propertyPath)
    {
        ArgumentNullException.ThrowIfNull(propertyPath);
        var segments = propertyPath.Split('.', StringSplitOptions.RemoveEmptyEntries);
        var contractForm = segments.Length > 0 && char.IsLower(segments[0][0]);
        return string.Join('.', segments.Select(segment => contractForm && !segment.Any(char.IsLower) ? segment : ConvertSegment(segment)));
    }

    private static string ConvertSegment(string segment)
    {
        // A segment without a lower case letter is a map key the caller sent ("TFR"), not a property name
        if (!segment.Any(char.IsLower))
        {
            return segment;
        }

        var bracket = segment.IndexOf('[', StringComparison.Ordinal);
        return bracket < 0
            ? JsonNamingPolicy.SnakeCaseLower.ConvertName(segment)
            : JsonNamingPolicy.SnakeCaseLower.ConvertName(segment[..bracket]) + segment[bracket..];
    }
}

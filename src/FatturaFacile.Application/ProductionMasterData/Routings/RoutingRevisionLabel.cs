// <copyright file="RoutingRevisionLabel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Computes the next routing revision label.</summary>
public static class RoutingRevisionLabel
{
    /// <summary>Gets the label after the given one: A to B, 1.0 to 2.0, R2 to R3, otherwise the label and 1.</summary>
    /// <param name="current">The current label.</param>
    /// <returns>The next label.</returns>
    public static string After(string current)
    {
        ArgumentException.ThrowIfNullOrEmpty(current);
        var dot = current.IndexOf('.', StringComparison.Ordinal);
        var head = dot < 0 ? current : current[..dot];
        var start = head.Length;
        while (start > 0 && char.IsAsciiDigit(head[start - 1]))
        {
            start--;
        }

        if (start < head.Length && long.TryParse(head[start..], NumberStyles.None, CultureInfo.InvariantCulture, out var number))
        {
            return head[..start] + (number + 1).ToString(CultureInfo.InvariantCulture) + (dot < 0 ? string.Empty : ".0");
        }

        var last = current[^1];
        return char.IsAsciiLetter(last) && last is not ('z' or 'Z') ? current[..^1] + (char)(last + 1) : current + "1";
    }
}

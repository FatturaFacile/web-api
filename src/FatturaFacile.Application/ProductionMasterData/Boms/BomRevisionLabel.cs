// <copyright file="BomRevisionLabel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Proposes revision labels.</summary>
public static class BomRevisionLabel
{
    /// <summary>Gets the label after the given one: the next letter or number, otherwise the label and version.</summary>
    /// <param name="current">The current label.</param>
    /// <param name="version">The current version.</param>
    /// <returns>The next label.</returns>
    public static string After(string current, int version)
    {
        ArgumentNullException.ThrowIfNull(current);
        return current switch
        {
            _ when current.Length == 1 && current[0] is >= 'A' and <= 'Y' => ((char)(current[0] + 1)).ToString(),
            _ when int.TryParse(current, NumberStyles.None, CultureInfo.InvariantCulture, out var number) => (number + 1).ToString(CultureInfo.InvariantCulture),
            _ => $"{current}.{version.ToString(CultureInfo.InvariantCulture)}",
        };
    }
}

// <copyright file="ConsignmentViolations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Domain.ConsignmentStock;

/// <summary>
/// The refusals of the consignment stock. The code is "consignment." followed by the key below "CONSIGNMENT.ERR.".
/// </summary>
public static class ConsignmentViolations
{
    /// <summary>The prefix of the codes.</summary>
    public const string CodePrefix = "consignment.";

    /// <summary>A business rule refusal.</summary>
    /// <param name="key">The key below "CONSIGNMENT.ERR.".</param>
    /// <param name="values">The values of the placeholders.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Rule(string key, params (string Name, object? Value)[] values)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(values);
        return new BusinessRuleViolationException(
            CodePrefix + key,
            "The consignment operation was refused: " + key + ".",
            values.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal));
    }
}

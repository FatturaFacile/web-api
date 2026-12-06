// <copyright file="ValidationErrorReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Reads the errors of a validation run by field, whether the validator prefixes the field with the property it validates
/// ("Input.") or not.
/// </summary>
public static class ValidationErrorReader
{
    public static string[] Of(IReadOnlyDictionary<string, string[]> errors, string field)
    {
        ArgumentNullException.ThrowIfNull(errors);
        return [.. errors.Where(e => string.Equals(Normalize(e.Key), field, StringComparison.Ordinal)).SelectMany(e => e.Value)];
    }

    public static string[] Fields(IReadOnlyDictionary<string, string[]> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        return [.. errors.Keys.Select(Normalize).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
    }

    private static string Normalize(string key) => key.StartsWith("Input.", StringComparison.Ordinal) ? key["Input.".Length..] : key;
}

// <copyright file="RequestContextValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// Normalization of the context values (tenant, user, company) sent by clients (Laravel "NormalizeTenantInput").
/// </summary>
public static class RequestContextValues
{
    private static readonly HashSet<string> NullishTokens =
        [with(StringComparer.OrdinalIgnoreCase), "default", "null", "undefined"];

    /// <summary>
    /// Normalizes the nullish values "default", "null", "undefined" and blank (case-insensitive) to <see langword="null"/>.
    /// </summary>
    /// <param name="value">The raw value.</param>
    /// <returns>The trimmed value, or <see langword="null"/>.</returns>
    public static string? NormalizeNullish(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) || NullishTokens.Contains(trimmed) ? null : trimmed;
    }

    /// <summary>
    /// Builds the translation parameters of a problem that names one value.
    /// </summary>
    /// <param name="name">The parameter name.</param>
    /// <param name="value">The value.</param>
    /// <returns>The parameters.</returns>
    public static IReadOnlyDictionary<string, object?> Parameter(string name, object? value) =>
        new Dictionary<string, object?>(StringComparer.Ordinal) { [name] = value };
}

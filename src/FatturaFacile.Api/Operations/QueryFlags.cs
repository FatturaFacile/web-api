// <copyright file="QueryFlags.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Operations;

/// <summary>
/// Reads boolean query string flags like Laravel "$request->boolean()".
/// </summary>
public static class QueryFlags
{
    private static readonly string[] TrueValues = ["1", "true", "on", "yes"];

    /// <summary>
    /// Parses a flag: "1", "true", "on" and "yes" (any case) are true, any other value is false.
    /// </summary>
    /// <param name="value">The raw value, or <see langword="null"/> when the parameter was not sent.</param>
    /// <returns><see langword="null"/> when the parameter was not sent, otherwise the flag.</returns>
    public static bool? Parse(string? value) =>
        value is null ? null : TrueValues.Contains(value.Trim(), StringComparer.OrdinalIgnoreCase);
}

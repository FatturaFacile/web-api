// <copyright file="QueryGuids.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Operations;

/// <summary>
/// Reads an identifier from a query string value.
/// </summary>
public static class QueryGuids
{
    /// <summary>
    /// Reads an identifier: <see langword="null"/> when the value is missing or blank, the identifier when it parses and the
    /// empty identifier (which no row has, so the request fails its existence rule) when it is malformed.
    /// </summary>
    /// <param name="value">The query string value.</param>
    /// <returns>The identifier, or <see langword="null"/>.</returns>
    public static Guid? Read(string? value)
    {
        Guid? result = null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            result = Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }

        return result;
    }
}

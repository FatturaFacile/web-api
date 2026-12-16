// <copyright file="QueryFlag.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Common;

/// <summary>Reads a yes/no value of a query string as Laravel does.</summary>
public static class QueryFlag
{
    private static readonly string[] Truthy = ["1", "true", "on", "yes"];

    /// <summary>Tells whether the value means yes.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for "1", "true", "on" and "yes".</returns>
    public static bool IsSet(string? value) => value is not null && Truthy.Contains(value, StringComparer.Ordinal);
}

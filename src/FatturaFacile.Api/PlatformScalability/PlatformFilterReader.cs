// <copyright file="PlatformFilterReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PlatformScalability;

namespace FatturaFacile.Api.PlatformScalability;

/// <summary>Reads the "filter[column]=value" query entries.</summary>
public static class PlatformFilterReader
{
    private const string Prefix = "filter[";

    /// <summary>Builds the filter of a query string.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="search">The free text.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns>The filter.</returns>
    public static DataFilter Read(IQueryCollection query, string? search, DateOnly? from, DateOnly? to)
    {
        ArgumentNullException.ThrowIfNull(query);
        var filter = query.Where(p => p.Key.StartsWith(Prefix, StringComparison.Ordinal) && p.Key is [.., ']'])
            .ToDictionary(p => p.Key[Prefix.Length..^1], p => p.Value.ToString(), StringComparer.Ordinal);
        return new DataFilter(search, filter, from, to);
    }
}

// <copyright file="GridRequestReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Api.Grid;

/// <summary>
/// HTTP helpers of the grid protocol: query string parsing and response envelopes.
/// </summary>
public static class GridRequestReader
{
    /// <summary>
    /// Parses the grid parameters of a query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <param name="defaultPerPage">The page size used when "per_page" is missing or not positive.</param>
    /// <returns>The grid request.</returns>
    public static GridRequest Read(IQueryCollection query, int defaultPerPage = GridRequest.DefaultPerPage)
    {
        ArgumentNullException.ThrowIfNull(query);
        return GridRequest.Parse(query.Select(pair => new KeyValuePair<string, IReadOnlyList<string?>>(pair.Key, [.. pair.Value])), defaultPerPage);
    }

    /// <summary>
    /// Wraps a grid result in the API envelope: rows with pagination meta, or distinct column values.
    /// </summary>
    /// <typeparam name="T">The row type.</typeparam>
    /// <param name="result">The grid result.</param>
    /// <returns>The envelope.</returns>
    public static object ToResponse<T>(GridResult<T> result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return result.IsValues ? ApiResponse.Values(result.Values!) : ApiResponse.Paged(result.Page!);
    }
}

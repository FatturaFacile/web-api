// <copyright file="ApiResponse.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Responses;

/// <summary>
/// Factory of the standard response envelopes.
/// </summary>
public static class ApiResponse
{
    /// <summary>
    /// The default message of a successful operation.
    /// </summary>
    public const string DefaultSuccessMessage = "Operation successful";

    /// <summary>
    /// The default message of a created resource.
    /// </summary>
    public const string DefaultCreatedMessage = "Resource created successfully";

    /// <summary>
    /// The message of a grid values response.
    /// </summary>
    public const string GridValuesMessage = "Grid values retrieved successfully";

    /// <summary>
    /// Builds a success envelope (HTTP 200).
    /// </summary>
    /// <typeparam name="T">The payload type.</typeparam>
    /// <param name="data">The payload.</param>
    /// <param name="message">The outcome message.</param>
    /// <param name="meta">The metadata, if any; an empty dictionary is omitted.</param>
    /// <returns>The envelope.</returns>
    public static ApiResponse<T> Success<T>(T? data, string message = DefaultSuccessMessage, IReadOnlyDictionary<string, object?>? meta = null) =>
        new(Success: true, message, data, meta is { Count: > 0 } ? meta : null);

    /// <summary>
    /// Builds a created envelope (HTTP 201).
    /// </summary>
    /// <typeparam name="T">The payload type.</typeparam>
    /// <param name="data">The created resource.</param>
    /// <param name="message">The outcome message.</param>
    /// <returns>The envelope.</returns>
    public static ApiResponse<T> Created<T>(T? data, string message = DefaultCreatedMessage) =>
        new(Success: true, message, data);

    /// <summary>
    /// Builds the envelope of a page of a grid: the rows in "data" and the pagination in "meta".
    /// </summary>
    /// <typeparam name="T">The row type.</typeparam>
    /// <param name="page">The page.</param>
    /// <param name="message">The outcome message.</param>
    /// <returns>The envelope.</returns>
    public static ApiResponse<IReadOnlyList<T>> Paged<T>(GridPagedResult<T> page, string message = DefaultSuccessMessage)
    {
        ArgumentNullException.ThrowIfNull(page);
        return new(Success: true, message, page.Items, page.ToMeta());
    }

    /// <summary>
    /// Builds the envelope of the distinct values of a grid column: "data" lists "{ value, count }" and "meta" has
    /// "column" and "truncated".
    /// </summary>
    /// <param name="result">The values.</param>
    /// <returns>The envelope.</returns>
    public static ApiResponse<IReadOnlyList<GridValue>> Values(GridValuesResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return new(
            Success: true,
            GridValuesMessage,
            result.Values,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["column"] = result.Column, ["truncated"] = result.Truncated });
    }
}

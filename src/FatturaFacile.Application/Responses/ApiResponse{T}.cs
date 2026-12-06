// <copyright file="ApiResponse{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Responses;

/// <summary>
/// The standard success envelope of the API (Laravel "ApiResponse::successResponse"):
/// "{ success, message, data, meta }", where "meta" is omitted when empty.
/// </summary>
/// <typeparam name="T">The payload type.</typeparam>
/// <param name="Success">Whether the operation succeeded; always <see langword="true"/> for this envelope.</param>
/// <param name="Message">The human-readable outcome.</param>
/// <param name="Data">The payload.</param>
/// <param name="Meta">The metadata (pagination, masked fields, grid values), or <see langword="null"/> when empty.</param>
public sealed record ApiResponse<T>(
    [property: JsonPropertyName("success")] bool Success,
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("data")] T? Data,
    [property: JsonPropertyName("meta")][property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyDictionary<string, object?>? Meta = null);

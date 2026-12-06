// <copyright file="JsonBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Api.Operations;

/// <summary>
/// Helpers for the endpoints whose request body is optional.
/// </summary>
public static class JsonBody
{
    private static readonly JsonElement Empty = JsonElement.Parse("{}");

    /// <summary>
    /// Gets the body of a request, or an empty JSON object when the request sent none.
    /// </summary>
    /// <param name="body">The body the binder read, or <see langword="null"/> when the request had none.</param>
    /// <returns>The body, or an empty JSON object.</returns>
    public static JsonElement OrEmpty(JsonElement? body) => body ?? Empty;
}

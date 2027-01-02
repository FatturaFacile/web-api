// <copyright file="PayloadBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the tests that call the request body readers without a host.</summary>
internal static class PayloadBody
{
    /// <summary>Parses a body.</summary>
    /// <param name="text">The JSON text.</param>
    /// <returns>The element.</returns>
    public static JsonElement Json(string text) => JsonElement.Parse(text);

    /// <summary>Gets the fields refused by a reading that must fail.</summary>
    /// <typeparam name="T">The type the reading would produce.</typeparam>
    /// <param name="read">The reading.</param>
    /// <returns>The refused fields, ordered.</returns>
    public static async Task<IReadOnlyList<string>> RefusedAsync<T>(Func<Task<T>> read)
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(read);
        return [.. error.Errors.Keys.Order(StringComparer.Ordinal)];
    }
}

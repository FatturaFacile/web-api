// <copyright file="TaxEngineGridResponses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.TaxEngine;

/// <summary>Builds the responses of the lists of the international tax engine.</summary>
public static class TaxEngineGridResponses
{
    /// <summary>Builds the response of a grid result: the distinct values of a column, or a page of rows with a translated message.</summary>
    /// <typeparam name="T">The row type.</typeparam>
    /// <param name="result">The grid result.</param>
    /// <param name="messages">The translated messages.</param>
    /// <param name="key">The key of the message of a page.</param>
    /// <param name="fallback">The English message of a page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    public static Task<IActionResult> ToResponseAsync<T>(this GridResult<T> result, ResourceMessages messages, string key, string fallback, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(messages);
        return ToResponseCoreAsync(result, messages, key, fallback, cancellationToken);
    }

    private static async Task<IActionResult> ToResponseCoreAsync<T>(GridResult<T> result, ResourceMessages messages, string key, string fallback, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return new OkObjectResult(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return new OkObjectResult(ApiResponse.Paged(result.Page!, message));
    }
}

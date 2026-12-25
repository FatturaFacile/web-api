// <copyright file="WithholdingGridResponses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.WithholdingRecipients;

/// <summary>Turns a grid result of the module into its response.</summary>
public static class WithholdingGridResponses
{
    /// <summary>Gets the response: the values of a column, or a page with the translated message.</summary>
    /// <typeparam name="T">The row type.</typeparam>
    /// <param name="result">The result.</param>
    /// <param name="messages">The translated messages.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    public static Task<IActionResult> ToWithholdingResponseAsync<T>(this GridResult<T> result, ResourceMessages messages, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(messages);
        return ToResponseCoreAsync(result, messages, cancellationToken);
    }

    private static async Task<IActionResult> ToResponseCoreAsync<T>(GridResult<T> result, ResourceMessages messages, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return new OkObjectResult(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("withholdingRecipients.message.listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return new OkObjectResult(ApiResponse.Paged(result.Page!, message));
    }
}

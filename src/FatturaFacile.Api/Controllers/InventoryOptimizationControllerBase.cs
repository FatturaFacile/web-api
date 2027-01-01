// <copyright file="InventoryOptimizationControllerBase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The responses shared by the inventory optimization controllers.</summary>
/// <param name="messages">The translated messages.</param>
public abstract class InventoryOptimizationControllerBase(ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the routes.</summary>
    protected const string Module = "inventory";

    /// <summary>A successful answer with its translated message.</summary>
    /// <typeparam name="T">The type of the data.</typeparam>
    /// <param name="result">The data.</param>
    /// <param name="key">The message key.</param>
    /// <param name="english">The English fallback.</param>
    /// <param name="status">The HTTP status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    protected async Task<IActionResult> AnswerAsync<T>(T result, string key, string english, int status, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("INVENTORY_OPTIMIZATION.MSG." + key, english, cancellationToken).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(result, message));
    }
}

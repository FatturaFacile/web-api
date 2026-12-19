// <copyright file="PayrollResponseController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The base of the payroll controllers that wrap their results in the standard response with a translated message.</summary>
/// <param name="messages">The translated messages.</param>
[ApiController]
[RequireTenantContext]
public abstract class PayrollResponseController(ResourceMessages messages) : ControllerBase
{
    private const string ListedKey = "payroll.message.listed";
    private const string ListedText = "Payroll data loaded.";
    private const string SavedKey = "payroll.message.saved";
    private const string SavedText = "Saved.";

    /// <summary>Wraps a list the grid produced.</summary>
    /// <typeparam name="T">The type of the rows.</typeparam>
    /// <param name="result">The grid result.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    protected Task<IActionResult> ListedAsync<T>(GridResult<T> result, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(result);
        return ListedCoreAsync(result, cancellationToken);
    }

    /// <summary>Wraps data read or saved, with the "loaded" message.</summary>
    /// <typeparam name="T">The type of the data.</typeparam>
    /// <param name="result">The data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    protected async Task<IActionResult> LoadedAsync<T>(T result, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(ListedKey, ListedText, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Wraps data that was saved.</summary>
    /// <typeparam name="T">The type of the data.</typeparam>
    /// <param name="result">The data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    protected async Task<IActionResult> SavedAsync<T>(T result, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(SavedKey, SavedText, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Wraps data that was created.</summary>
    /// <typeparam name="T">The type of the data.</typeparam>
    /// <param name="result">The data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    protected async Task<IActionResult> CreatedAsync<T>(T result, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(SavedKey, SavedText, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    private async Task<IActionResult> ListedCoreAsync<T>(GridResult<T> result, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync(ListedKey, ListedText, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}

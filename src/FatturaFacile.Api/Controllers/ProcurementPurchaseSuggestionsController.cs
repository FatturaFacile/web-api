// <copyright file="ProcurementPurchaseSuggestionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The purchase suggestions of the procurement module (Laravel "PurchaseSuggestionController"): list, generate, order and dismiss.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/purchase-suggestions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementPurchaseSuggestionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the purchase suggestions, the earliest required day first (the "status" filter and the grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of suggestions.</returns>
    [HttpGet("", Name = "procurement.suggestions.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(ProcurementInsightsHttp.ReadSuggestions(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_suggestions_retrieved", "Purchase suggestions retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ProcurementHttp.Envelope(result, message));
    }

    /// <summary>
    /// Generates the suggestions the stock needs and returns the ones that were created. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestions that were created.</returns>
    [HttpPost("generate", Name = "procurement.suggestions.generate")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PurchaseSuggestionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Generate(CancellationToken cancellationToken)
    {
        var created = await mediator.Send(new GeneratePurchaseSuggestionsCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_suggestions_generated", "Purchase suggestions generated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(created, message));
    }

    /// <summary>
    /// Orders open suggestions: one draft purchase order per supplier. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body: "suggestion_ids".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The orders that were created.</returns>
    [HttpPost("convert", Name = "procurement.suggestions.convert")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PurchaseOrderDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Convert([FromBody] JsonElement body, [FromServices] IValidator<ConvertPurchaseSuggestionsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PurchaseSuggestionConvertPayload.Parse(body).EnsureAsync(validator, cancellationToken).ConfigureAwait(false);
        var orders = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_suggestions_converted", "Purchase suggestions ordered successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(orders, message));
    }

    /// <summary>
    /// Discards an open suggestion. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The suggestion.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dismissed suggestion.</returns>
    [HttpPost("{id:guid}/dismiss", Name = "procurement.suggestions.dismiss")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseSuggestionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dismiss(Guid id, CancellationToken cancellationToken)
    {
        var suggestion = await mediator.Send(new DismissPurchaseSuggestionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_suggestion_dismissed", "Purchase suggestion dismissed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(suggestion, message));
    }
}

// <copyright file="OpenApiInvoiceStoreActionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.OpenApiInvoice;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.OpenApiInvoice;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The actions on the Italian stores and their journal.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(OaiRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OpenApiInvoiceStoreActionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Discards a store and its PEM.</summary>
    /// <param name="storeId">The store.</param>
    /// <param name="body">The optional reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the discarded store.</returns>
    [HttpDelete("stores/{storeId}", Name = "openapi-invoice.stores.discard")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JsonElement>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Discard(string storeId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OaiDiscardStoreBody? body, CancellationToken cancellationToken)
    {
        var store = await mediator.Send(new DiscardOaiStoreCommand(storeId, body?.Reason), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.store_discarded", "Store discarded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(store, message));
    }

    /// <summary>Activates a store again.</summary>
    /// <param name="storeId">The store.</param>
    /// <param name="body">The optional years.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the store.</returns>
    [HttpPatch("stores/{storeId}/activate", Name = "openapi-invoice.stores.activate")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JsonElement>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Activate(string storeId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OaiActivateStoreBody? body, CancellationToken cancellationToken)
    {
        var store = await mediator.Send(new ActivateOaiStoreCommand(storeId, body?.Years), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.store_activated", "Store activated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(store, message));
    }

    /// <summary>Closes a store or sends an emergency report, offline or inactivity communication.</summary>
    /// <param name="storeId">The store.</param>
    /// <param name="storeAction">The action.</param>
    /// <param name="body">The data of the action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the journaled action.</returns>
    [HttpPost("stores/{storeId}/actions/{storeAction:regex(" + OaiStoreActions.Pattern + ")}", Name = "openapi-invoice.stores.action")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiStoreEventDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Run(string storeId, string storeAction, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var command = new RunOaiStoreActionCommand(storeId, storeAction, OaiRoutes.Body(body ?? default));
        var journaled = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.store_action_done", "Store action completed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(journaled, message));
    }

    /// <summary>Lists the journal of store actions.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet("store-events", Name = "openapi-invoice.store-events.index")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OaiStoreEventDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Events(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListOaiStoreEventsQuery(GridRequestReader.Read(Request.Query), query.ReadText("store_id"), query.ReadText("fiscal_id"), query.ReadText("action"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("openapi_invoice.messages.listed", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Mirrors the remote store events.</summary>
    /// <param name="body">The optional filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("store-events/sync", Name = "openapi-invoice.store-events.sync")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiSyncResultDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SyncEvents([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OaiStoreEventSyncBody? body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SyncOaiStoreEventsCommand(body?.StoreId, body?.FiscalId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.synced", "Synchronised.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows a journaled store action.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The event.</returns>
    [HttpGet("store-events/{id:guid}", Name = "openapi-invoice.store-events.show")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<OaiStoreEventDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowEvent(Guid id, CancellationToken cancellationToken)
    {
        var journaled = await mediator.Send(new GetOaiStoreEventQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.loaded", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(journaled, message));
    }
}

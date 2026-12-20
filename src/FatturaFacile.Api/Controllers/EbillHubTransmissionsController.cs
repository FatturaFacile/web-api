// <copyright file="EbillHubTransmissionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PagoPaEbillHub;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PagoPaEbillHub;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The invoices sent through the eBill hub (Laravel "EbillTransmissionController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal/ebill/transmissions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EbillHubTransmissionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = EbillHubBillersController.Module;

    /// <summary>Lists the transmissions that a biller profile sends, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "ebill-hub.transmissions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EbillHubTransmissionDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEbillHubTransmissionsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "ebill_hub.message.transmissions_listed", "eBill transmissions retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the transmissions of an invoice with their trail, newest first.</summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("by-invoice/{invoiceId:guid}", Name = "ebill-hub.transmissions.by-invoice")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EbillHubTransmissionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ByInvoice(Guid invoiceId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEbillHubTransmissionsByInvoiceQuery(invoiceId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ebill_hub.message.transmissions_loaded", "eBill transmissions of the invoice retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Sends an issued invoice: as an eBill when its customer is subscribed to the biller, and through the fallback channel of the
    /// biller otherwise or when force_fallback is set. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body: invoice_id, and optionally biller_profile_id and force_fallback.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dispatch", Name = "ebill-hub.transmissions.dispatch")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillHubTransmissionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dispatch([FromBody] JsonElement body, [FromServices] IValidator<DispatchEbillCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EbillHubPayload.DispatchAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ebill_hub.message.transmission_dispatched", "Invoice dispatched.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads from the networks what happened to the transmissions that are still open and applies it.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("sync", Name = "ebill-hub.transmissions.sync")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillHubSyncDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Sync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SyncEbillTransmissionsCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ebill_hub.message.synced", "eBill transmissions synchronized.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows a transmission with its trail.</summary>
    /// <param name="id">The transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "ebill-hub.transmissions.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<EbillHubTransmissionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEbillHubTransmissionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ebill_hub.message.transmission_loaded", "eBill transmission retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Sends the invoice of a transmission through the fallback channel of its biller profile; one the debtor approved or paid is refused,
    /// and one that already went through the channel is returned as it is.
    /// </summary>
    /// <param name="id">The transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/fallback", Name = "ebill-hub.transmissions.fallback")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillHubTransmissionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Fallback(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FallbackEbillTransmissionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ebill_hub.message.transmission_fallback", "Invoice sent through the fallback channel.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Sends the invoice of a rejected, failed or cancelled transmission again as a new transmission, which is returned; any other
    /// transmission is refused. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/redispatch", Name = "ebill-hub.transmissions.redispatch")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillHubTransmissionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Redispatch(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RedispatchEbillTransmissionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ebill_hub.message.transmission_redispatched", "Invoice dispatched again.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

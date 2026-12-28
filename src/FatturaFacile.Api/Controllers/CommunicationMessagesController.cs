// <copyright file="CommunicationMessagesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Communication;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Template messages, documents and the delivery log.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CommunicationRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CommunicationMessagesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Sends a message built from a template.</summary>
    /// <param name="input">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the logged attempt, or 502 when the provider failed.</returns>
    [HttpPost("messages/send", Name = "communication.messages.send")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeliveryLogDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<DeliveryLogDto>>(StatusCodes.Status502BadGateway)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Send([FromBody] SendMessageInput input, CancellationToken cancellationToken)
    {
        var log = await mediator.Send(new SendMessageCommand(input), cancellationToken).ConfigureAwait(false);
        return await DeliveryResponses.CreateAsync(log, messages, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sends an invoice, a quote or a delivery note on a channel. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="input">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the logged attempt, or 502 when the provider failed.</returns>
    [HttpPost("documents/send", Name = "communication.documents.send")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeliveryLogDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ApiResponse<DeliveryLogDto>>(StatusCodes.Status502BadGateway)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SendDocument([FromBody] DocumentSendInput input, CancellationToken cancellationToken)
    {
        var log = await mediator.Send(new SendDocumentCommand(input), cancellationToken).ConfigureAwait(false);
        return await DeliveryResponses.CreateAsync(log, messages, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the delivery log, newest first.</summary>
    /// <param name="documentId">Only of this document.</param>
    /// <param name="channel">Only of this channel.</param>
    /// <param name="status">Only with this outcome.</param>
    /// <param name="messageType">Only of this kind.</param>
    /// <param name="from">From this day.</param>
    /// <param name="to">To this day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of attempts, or the values of a column.</returns>
    [HttpGet("deliveries", Name = "communication.deliveries")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DeliveryLogDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Deliveries(
        [FromQuery(Name = "document_id")] Guid? documentId,
        [FromQuery(Name = "channel")] string? channel,
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "message_type")] string? messageType,
        [FromQuery(Name = "from")] string? from,
        [FromQuery(Name = "to")] string? to,
        CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var query = new ListDeliveriesQuery(grid, documentId, channel, status, messageType, from, to);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("communication.messages.deliveries_listed", "Deliveries loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows one delivery attempt.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The attempt.</returns>
    [HttpGet("deliveries/{id:guid}", Name = "communication.deliveries.show")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<DeliveryLogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delivery(Guid id, CancellationToken cancellationToken)
    {
        var log = await mediator.Send(new GetDeliveryQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.delivery_loaded", "Delivery loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(log, message));
    }
}

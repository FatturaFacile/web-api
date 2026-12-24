// <copyright file="CustomsShipmentRequestsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Customs;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The shipment requests sent through the portal (Laravel "ShipmentRequestController", module "customs").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/customs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomsShipmentRequestsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CustomsSettingsController.Module;

    /// <summary>Lists the shipment requests of the customers, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("shipment-requests", Name = "customs.shipment-requests.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsShipmentRequestDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListCustomsShipmentRequestsQuery(query.ReadText("status"), GridRequestReader.Read(Request.Query));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "customs.message.shipment_requests_listed", "Shipment requests retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Turns a pending request into a dossier.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("shipment-requests/{id:guid}/accept", Name = "customs.shipment-requests.accept")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Accept(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AcceptCustomsShipmentRequestCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsDossierPayload.AcceptAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.shipment_request_accepted", "Shipment request accepted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Refuses a pending request.</summary>
    /// <param name="id">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("shipment-requests/{id:guid}/refuse", Name = "customs.shipment-requests.refuse")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsShipmentRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Refuse(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RefuseCustomsShipmentRequestCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.shipment_request_refused", "Shipment request refused.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

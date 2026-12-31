// <copyright file="CustomsPortalController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Customs;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Portal;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Customs.Portal;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// What a customer sees of its shipments through the magic link of the portal (Laravel "CustomsPortalController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/portal/customs/{token}")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.CustomsPortalPolicy)]
public sealed class CustomsPortalController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the dossiers of the customer.</summary>
    /// <param name="token">The secret of the magic link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dossiers", Name = "portal.customs.dossiers")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsPortalDossierDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> Dossiers(string token, CancellationToken cancellationToken)
    {
        var query = new ListCustomsPortalDossiersQuery(token, GridRequestReader.Read(Request.Query), Client());
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "customs.message.dossiers_listed", "Dossiers retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the shipment requests of the customer.</summary>
    /// <param name="token">The secret of the magic link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("shipment-requests", Name = "portal.customs.shipment-requests.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsShipmentRequestDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> Requests(string token, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCustomsPortalShipmentRequestsQuery(token), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.shipment_requests_listed", "Shipment requests retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Asks for a shipment. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="token">The secret of the magic link.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("shipment-requests", Name = "portal.customs.shipment-requests.store")]
    [ProducesResponseType<ApiResponse<CustomsShipmentRequestDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreRequest(
        string token,
        [FromBody] JsonElement body,
        [FromServices] IValidator<CreateCustomsPortalShipmentRequestCommand> validator,
        CancellationToken cancellationToken)
    {
        var start = new CreateCustomsPortalShipmentRequestCommand { Token = token, Client = Client() };
        var command = await CustomsAssessmentPayload.ShipmentAsync(start, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.shipment_requested", "Shipment requested.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    private PortalClientInfo Client() => new(PortalHttpRequest.IpAddress(HttpContext), PortalHttpRequest.UserAgent(Request));
}

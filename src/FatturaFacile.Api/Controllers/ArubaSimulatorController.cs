// <copyright file="ArubaSimulatorController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.ArubaEInvoicing;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The sandbox of the Aruba module: it makes Aruba and the SDI send notifications and invoices, so that the whole flow can be tried offline.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/aruba/simulator")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ArubaSimulatorController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = SalesOrdersController.Module;

    /// <summary>Lists the notifications the simulator can produce.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("types", Name = "aruba.simulator.types")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ArubaSimulatorTypesDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Types(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListArubaSimulatorTypesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.simulator_types", "Simulator notification types retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Makes the SDI send a notification about an invoice.</summary>
    /// <param name="body">The request body: transmission_id and notification_type.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("notification", Name = "aruba.simulator.notification")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ArubaTransmissionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Notification([FromBody] JsonElement body, [FromServices] IValidator<SimulateArubaNotificationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ArubaPayload.NotificationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.simulated_notification", "Notification simulated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Makes a supplier invoice arrive through Aruba, addressed to the company unless the body names another receiver.</summary>
    /// <param name="body">The request body: country_receiver, vatcode_receiver and fiscalcode_receiver, all optional.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("received-invoice", Name = "aruba.simulator.received-invoice")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ArubaTransmissionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReceivedInvoice([FromBody] JsonElement body, [FromServices] IValidator<SimulateArubaReceivedInvoiceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ArubaPayload.ReceivedInvoiceAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.simulated_invoice", "Received invoice simulated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}

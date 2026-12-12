// <copyright file="InventoryWeighbridgeController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Weighbridge;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The weighbridge of the inventory (Laravel "WeighbridgeController", module "inventory"): vehicle cards, device readings and
/// two-pass weighing tickets billed on a delivery note line.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/weighbridge")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryWeighbridgeController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>Lists the vehicle cards by plate.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of cards, or the distinct values of a column.</returns>
    [HttpGet("vehicles", Name = "inventory.weighbridge.vehicles.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WeighbridgeVehicleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Vehicles(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListWeighbridgeVehiclesQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.weighbridge.vehicles_listed", "Vehicle cards retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a vehicle card.</summary>
    /// <param name="body">The card.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The vehicle card created.</returns>
    [HttpPost("vehicles", Name = "inventory.weighbridge.vehicles.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WeighbridgeVehicleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreVehicle([FromBody] JsonElement body, [FromServices] IValidator<CreateWeighbridgeVehicleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WeighbridgePayloads.VehicleAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var vehicle = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.weighbridge.vehicle_created", "Vehicle card created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(vehicle, message));
    }

    /// <summary>Stores a value read from a weighbridge device.</summary>
    /// <param name="body">The reading.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The device reading.</returns>
    [HttpPost("readings", Name = "inventory.weighbridge.readings.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WeighbridgeReadingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreReading([FromBody] JsonElement body, [FromServices] IValidator<StoreWeighbridgeReadingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WeighbridgePayloads.ReadingAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var reading = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.weighbridge.reading_stored", "Reading stored successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(reading, message));
    }

    /// <summary>Gets the latest reading of a device.</summary>
    /// <param name="deviceCode">The device code.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The device reading.</returns>
    [HttpGet("readings/latest", Name = "inventory.weighbridge.readings.latest")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<WeighbridgeReadingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> LatestReading([FromQuery(Name = "device_code")] string? deviceCode, [FromServices] IValidator<GetLatestWeighbridgeReadingQuery> validator, CancellationToken cancellationToken)
    {
        var query = await new JsonFieldReader().EnsureTypesAsync(new GetLatestWeighbridgeReadingQuery(deviceCode), validator, cancellationToken).ConfigureAwait(false);
        var reading = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.weighbridge.reading_retrieved", "Reading retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(reading, message));
    }

    /// <summary>Lists the weighing tickets, the latest first weighing first.</summary>
    /// <param name="status">The status to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of tickets, or the distinct values of a column.</returns>
    [HttpGet("tickets", Name = "inventory.weighbridge.tickets.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WeighbridgeTicketDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Tickets([FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListWeighbridgeTicketsQuery(GridRequestReader.Read(Request.Query), status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.weighbridge.tickets_listed", "Weighing tickets retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Opens a ticket with the first weighing of a vehicle.</summary>
    /// <param name="body">The first weighing.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The weighing ticket.</returns>
    [HttpPost("tickets", Name = "inventory.weighbridge.tickets.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WeighbridgeTicketDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Open([FromBody] JsonElement body, [FromServices] IValidator<OpenWeighbridgeTicketCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WeighbridgePayloads.OpenAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var ticket = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.weighbridge.ticket_opened", "Weighing ticket opened successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(ticket, message));
    }

    /// <summary>Takes the second weighing of a ticket (typed, from a reading or with the stored tare) and closes it.</summary>
    /// <param name="id">The ticket.</param>
    /// <param name="body">The second weighing.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The weighing ticket.</returns>
    [HttpPost("tickets/{id:guid}/second-weighing", Name = "inventory.weighbridge.tickets.second-weighing")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WeighbridgeTicketDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SecondWeighing(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<SecondWeighingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WeighbridgePayloads.SecondAsync(id, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        var ticket = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.weighbridge.ticket_closed", "Weighing ticket closed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(ticket, message));
    }

    /// <summary>Bills a closed ticket on a delivery note line.</summary>
    /// <param name="id">The ticket.</param>
    /// <param name="body">The line and the billing unit.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The weighing ticket.</returns>
    [HttpPost("tickets/{id:guid}/bill", Name = "inventory.weighbridge.tickets.bill")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WeighbridgeTicketDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Bill(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<BillWeighbridgeTicketCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WeighbridgePayloads.BillAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var ticket = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.weighbridge.ticket_billed", "Weighing ticket billed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(ticket, message));
    }
}

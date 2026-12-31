// <copyright file="AdrEquipmentController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DangerousGoods;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DangerousGoods;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The ADR certificates of drivers and equipment of vehicles.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AdrEquipmentController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "dangerous_goods";

    /// <summary>Lists the drivers.</summary>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("adr/drivers", Name = "adr.drivers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Drivers(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListAdrDriversQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.listed", "Records retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds a driver.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("adr/drivers", Name = "adr.drivers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreDriver([FromBody] JsonElement body, [FromServices] IValidator<SaveAdrDriverCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DangerousGoodsPayload.DriverAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.driver_saved", "Record saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Changes a driver.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPut("adr/drivers/{id:guid}", Name = "adr.drivers.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateDriver(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveAdrDriverCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DangerousGoodsPayload.DriverAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.driver_saved", "Record saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a driver.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpDelete("adr/drivers/{id:guid}", Name = "adr.drivers.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> DestroyDriver(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteAdrDriverCommand { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.driver_deleted", "Record deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Lists the vehicles.</summary>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("adr/vehicles", Name = "adr.vehicles.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Vehicles(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListAdrVehiclesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.listed", "Records retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds a vehicle.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("adr/vehicles", Name = "adr.vehicles.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreVehicle([FromBody] JsonElement body, [FromServices] IValidator<SaveAdrVehicleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DangerousGoodsPayload.VehicleAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.vehicle_saved", "Record saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Changes a vehicle.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPut("adr/vehicles/{id:guid}", Name = "adr.vehicles.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateVehicle(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveAdrVehicleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DangerousGoodsPayload.VehicleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.vehicle_saved", "Record saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a vehicle.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpDelete("adr/vehicles/{id:guid}", Name = "adr.vehicles.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> DestroyVehicle(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteAdrVehicleCommand { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.vehicle_deleted", "Record deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}

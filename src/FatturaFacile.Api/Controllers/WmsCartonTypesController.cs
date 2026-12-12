// <copyright file="WmsCartonTypesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.CartonTypes;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The carton types of the packing stations, module "wms" (Laravel "Picking\CartonTypeController"): list, create, show, change and
/// delete.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/packing/carton-types")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsCartonTypesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the carton types by code.</summary>
    /// <param name="isActive">The state to keep.</param>
    /// <param name="search">Part of the code or the name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of carton types, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.packing.carton-types.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CartonTypeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "is_active")] string? isActive,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCartonTypesQuery(GridRequestReader.Read(Request.Query), isActive, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.carton_types_retrieved", "Carton types", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a carton type. The code is unique in the company and the maximum weight, when sent, must exceed the tare. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The carton type.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the carton type.</returns>
    [HttpPost("", Name = "wms.packing.carton-types.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CartonTypeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCartonTypeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.CreateCartonTypeAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var carton = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.carton_type_created", "Carton type created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(carton, message));
    }

    /// <summary>Shows a carton type.</summary>
    /// <param name="id">The carton type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The carton type as stored.</returns>
    [HttpGet("{id:guid}", Name = "wms.packing.carton-types.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<CartonTypeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var carton = await mediator.Send(new GetCartonTypeQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.carton_type_retrieved", "Carton type retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(carton, message));
    }

    /// <summary>
    /// Changes a carton type; a field that is not sent stays as it is. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The carton type.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The carton type as it is now.</returns>
    [HttpPut("{id:guid}", Name = "wms.packing.carton-types.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CartonTypeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCartonTypeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.UpdateCartonTypeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var carton = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.carton_type_updated", "Carton type updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(carton, message));
    }

    /// <summary>Deletes a carton type (soft delete). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The carton type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204 without content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.packing.carton-types.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCartonTypeCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}

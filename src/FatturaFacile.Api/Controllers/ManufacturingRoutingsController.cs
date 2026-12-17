// <copyright file="ManufacturingRoutingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProductionMasterData;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProductionMasterData.Routings;
using FatturaFacile.Application.ProductionMasterData.Routings.Calculation;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The routings, module "manufacturing".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/manufacturing/routings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ManufacturingRoutingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "manufacturing";

    /// <summary>Lists the routings.</summary>
    /// <param name="itemId">The produced item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "manufacturing.routings.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RoutingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "mfg_item_id")] string? itemId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRoutingsQuery(GridRequestReader.Read(Request.Query), itemId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("manufacturingApi.message.routings", "Routings", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a routing with its operations.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "manufacturing.routings.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RoutingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRoutingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RoutingPayload.RoutingAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.routing_saved", "Routing saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a routing with its operations.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "manufacturing.routings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RoutingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRoutingQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.routing", "Routing", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a routing and, when sent, its whole operation list.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "manufacturing.routings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RoutingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRoutingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RoutingPayload.RoutingChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.routing_saved", "Routing saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a routing.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "manufacturing.routings.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRoutingCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Copies a routing into its next revision, as a draft.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/clone-revision", Name = "manufacturing.routings.clone_revision")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RoutingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CloneRevision(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var revision = reader.ReadString(body, "revision").Value;
        var result = await mediator.Send(new CloneRoutingRevisionCommand(id, revision), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.routing_cloned", "Routing revision created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Simulates the lead time and standard cost of a lot.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/calculate-lead-time-and-cost", Name = "manufacturing.routings.calculate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RoutingCalculationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Calculate(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CalculateRoutingQuery> validator, CancellationToken cancellationToken)
    {
        var query = await RoutingPayload.CalculationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.routing_calculation", "Lead time and standard cost", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

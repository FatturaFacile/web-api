// <copyright file="ResourceAllocationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ResourceCapacity;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ResourceCapacity;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Tentative and committed bookings of employees, module "resource_planning". Send an "Idempotency-Key" header to make retries of the writes safe.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/resource-planning")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ResourceAllocationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "resource_planning";
    private const int RowsPerPage = 200;

    /// <summary>Lists the allocations that overlap a window.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("allocations", Name = "resource-planning.allocations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRpAllocationsQuery(GridRequestReader.Read(Request.Query, RowsPerPage), RpWindowReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var page = result.Page!;
        var message = await messages.TranslateAsync("rp.message.allocations", "Allocations retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page.Items, message, page.ToMeta()));
    }

    /// <summary>Books an employee on a project or holds them for an opportunity.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("allocations", Name = "resource-planning.allocations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRpAllocationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RpPayload.CreateAllocationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.allocation_created", "Resource allocated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Deletes an allocation.</summary>
    /// <param name="id">The allocation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("allocations/{id:guid}", Name = "resource-planning.allocations.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRpAllocationCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Planned against actual hours of an allocation.</summary>
    /// <param name="id">The allocation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("allocations/{id:guid}/actuals", Name = "resource-planning.allocations.actuals")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actuals(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRpAllocationActualsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.allocation_actuals", "Allocation actuals.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Commits a tentative booking.</summary>
    /// <param name="id">The allocation.</param>
    /// <param name="body">The body, may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("allocations/{id:guid}/convert-to-hard", Name = "resource-planning.allocations.convert")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Convert(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<ConvertRpAllocationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RpPayload.ConvertAsync(id, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.allocation_committed", "Booking committed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shifts, hands over, splits or resizes an allocation.</summary>
    /// <param name="id">The allocation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("allocations/{id:guid}/rebalance", Name = "resource-planning.allocations.rebalance")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Rebalance(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RebalanceRpAllocationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RpPayload.RebalanceAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.allocation_rebalanced", "Allocation rebalanced.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

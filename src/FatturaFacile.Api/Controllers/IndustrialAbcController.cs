// <copyright file="IndustrialAbcController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.IndustrialCosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.IndustrialCosting.Abc;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The activity based costing, module "industrial_costing".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/industrial-accounting/abc")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IndustrialAbcController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "industrial_costing";

    /// <summary>Lists the activity pools.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("pools", Name = "industrial.abc.pools.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ActivityPoolDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Pools(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListActivityPoolsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("industrialCostingApi.message.listed", "Records retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates an activity pool. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("pools", Name = "industrial.abc.pools.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ActivityPoolDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StorePool([FromBody] JsonElement body, [FromServices] IValidator<CreateActivityPoolCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IndustrialAbcPayload.CreatePoolAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("industrialCostingApi.message.saved", "Record saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes an activity pool.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("pools/{id:guid}", Name = "industrial.abc.pools.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ActivityPoolDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdatePool(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateActivityPoolCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IndustrialAbcPayload.UpdatePoolAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("industrialCostingApi.message.saved", "Record saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes an activity pool.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("pools/{id:guid}", Name = "industrial.abc.pools.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyPool(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteActivityPoolCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Costs batches; they are stored unless "persist" is false.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("calculations/compute", Name = "industrial.abc.compute")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AbcComputedDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Compute([FromBody] JsonElement body, [FromServices] IValidator<ComputeAbcCostingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IndustrialAbcPayload.ComputeAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("industrialCostingApi.message.computed", "Costing computed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the stored calculations, filtered by "product_family" and "eroding".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("calculations", Name = "industrial.abc.calculations")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AbcCalculationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Calculations(CancellationToken cancellationToken)
    {
        var filters = Request.Query;
        var query = new ListAbcCalculationsQuery(GridRequestReader.Read(filters), filters["product_family"], Flag("eroding"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("industrialCostingApi.message.listed", "Records retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Gets the contribution margins grouped by "group_by" (product, family or customer).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("contribution-margin", Name = "industrial.abc.contribution-margin")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContributionMarginDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ContributionMargin(CancellationToken cancellationToken)
    {
        var filters = Request.Query;
        var requested = filters["group_by"].ToString();
        var groupBy = string.Equals(requested, "family", StringComparison.Ordinal) || string.Equals(requested, "customer", StringComparison.Ordinal) ? requested : "product";
        var result = await mediator.Send(new GetContributionMarginQuery(groupBy, filters["from"], filters["to"]), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("industrialCostingApi.message.loaded", "Record retrieved", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["group_by"] = groupBy };
        return Ok(ApiResponse.Success(result, message, meta));
    }

    private bool? Flag(string name)
    {
        var filters = Request.Query;
        var value = filters[name].ToString();
        return value.Length == 0 ? null : string.Equals(value, "1", StringComparison.Ordinal) || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
    }
}

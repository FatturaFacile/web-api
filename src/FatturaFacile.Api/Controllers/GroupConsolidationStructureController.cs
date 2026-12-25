// <copyright file="GroupConsolidationStructureController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.GroupConsolidation;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.GroupConsolidation;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Ownership tree and exchange rates of a perimeter.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GroupConsolidationRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GroupConsolidationStructureController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the entities.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/nodes", Name = "group-consolidation.nodes.index")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NodeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Nodes(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOwnershipNodesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The ownership tree; "meta" tells whether it is consistent.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/ownership-tree", Name = "group-consolidation.nodes.tree")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NodeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Tree(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOwnershipTreeQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["valid"] = result.Issues.Count == 0, ["issues"] = result.Issues };
        return Ok(ApiResponse.Success(result.Roots, message, meta));
    }

    /// <summary>Adds an entity.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("perimeters/{id:guid}/nodes", Name = "group-consolidation.nodes.store")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NodeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> StoreNode(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveOwnershipNodeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GroupConsolidationPayload.NodeAsync(nodeId: null, id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("NODE_SAVED", "The ownership node was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes an entity.</summary>
    /// <param name="nodeId">The node.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("nodes/{nodeId:guid}", Name = "group-consolidation.nodes.update")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NodeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> UpdateNode(Guid nodeId, [FromBody] JsonElement body, [FromServices] IValidator<SaveOwnershipNodeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GroupConsolidationPayload.NodeAsync(nodeId, perimeterId: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("NODE_SAVED", "The ownership node was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes an entity.</summary>
    /// <param name="nodeId">The node.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("nodes/{nodeId:guid}", Name = "group-consolidation.nodes.destroy")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> DestroyNode(Guid nodeId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteOwnershipNodeCommand(nodeId), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("NODE_DELETED", "The ownership node was deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Lists the exchange rates.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/fx-rates", Name = "group-consolidation.rates.index")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExchangeRateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Rates(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListExchangeRatesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Replaces the exchange rates.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("perimeters/{id:guid}/fx-rates", Name = "group-consolidation.rates.replace")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExchangeRateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> ReplaceRates(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReplaceExchangeRatesCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GroupConsolidationPayload.RatesAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("RATES_SAVED", "The exchange rates were saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("CONS.MSG." + key, fallback, cancellationToken);
}

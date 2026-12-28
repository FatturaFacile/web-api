// <copyright file="GroupConsolidationAdjustmentsController.cs" company="Fattura Facile">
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

/// <summary>Unrealized profit lots and goodwill write-downs of a consolidation.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GroupConsolidationRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GroupConsolidationAdjustmentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The intragroup lots.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/inventory-eliminations", Name = "group-consolidation.lots.index")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LotDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListLotsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LISTED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records a lot.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("perimeters/{id:guid}/inventory-eliminations", Name = "group-consolidation.lots.store")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LotDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveLotCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GroupConsolidationPayload.LotAsync(lotId: null, id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOT_SAVED", "The lot was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Previews the unrealized profit and the deferred tax; nothing is stored.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("perimeters/{id:guid}/inventory-eliminations/calculate", Name = "group-consolidation.lots.calculate")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LotCalculationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> Calculate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CalculateLotsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOTS_CALCULATED", "The unrealized profit was calculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates lots from the intragroup sales of the general ledger.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("perimeters/{id:guid}/inventory-eliminations/import-sources", Name = "group-consolidation.lots.import-sources")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LotDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> ImportSources(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ImportLotsCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOTS_IMPORTED", "The lots were imported.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a lot.</summary>
    /// <param name="lotId">The lot.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("inventory-eliminations/{lotId:guid}", Name = "group-consolidation.lots.update")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid lotId, [FromBody] JsonElement body, [FromServices] IValidator<SaveLotCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GroupConsolidationPayload.LotAsync(lotId, perimeterId: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOT_SAVED", "The lot was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes a lot.</summary>
    /// <param name="lotId">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("inventory-eliminations/{lotId:guid}", Name = "group-consolidation.lots.destroy")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid lotId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteLotCommand(lotId), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOT_DELETED", "The lot was deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>The goodwill schedules of the last run.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/goodwill", Name = "group-consolidation.goodwill")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GoodwillDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Goodwill(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGoodwillQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records a write-down of a goodwill.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="nodeId">The entity.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("perimeters/{id:guid}/goodwill/{nodeId:guid}/impairments", Name = "group-consolidation.goodwill.impairment")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ImpairmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> Impairment(Guid id, Guid nodeId, [FromBody] JsonElement body, [FromServices] IValidator<RecordImpairmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GroupConsolidationPayload.ImpairmentAsync(id, nodeId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("IMPAIRMENT_SAVED", "The write-down was recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("CONS.MSG." + key, fallback, cancellationToken);
}

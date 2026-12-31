// <copyright file="GroupConsolidationPerimetersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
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

/// <summary>Consolidation perimeters and their audit trail.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GroupConsolidationRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GroupConsolidationPerimetersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the perimeters; "fiscal_year" and "status" filter them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters", Name = "group-consolidation.perimeters.index")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PerimeterDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var list = new ListPerimetersQuery(GridRequestReader.Read(Request.Query), query.ReadInt("fiscal_year"), query.ReadText("status"));
        var result = await mediator.Send(list, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await MessageAsync("LISTED", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a perimeter.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("perimeters", Name = "group-consolidation.perimeters.store")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PerimeterDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SavePerimeterCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GroupConsolidationPayload.PerimeterAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("PERIMETER_SAVED", "The consolidation perimeter was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a perimeter.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}", Name = "group-consolidation.perimeters.show")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<PerimeterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPerimeterQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a perimeter.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("perimeters/{id:guid}", Name = "group-consolidation.perimeters.update")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PerimeterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SavePerimeterCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GroupConsolidationPayload.PerimeterAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("PERIMETER_SAVED", "The consolidation perimeter was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a perimeter.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("perimeters/{id:guid}", Name = "group-consolidation.perimeters.destroy")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePerimeterCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("PERIMETER_DELETED", "The consolidation perimeter was deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>The audit trail of a perimeter.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/audit-trail", Name = "group-consolidation.perimeters.audit-trail")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PerimeterAuditDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AuditTrail(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPerimeterAuditQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("CONS.MSG." + key, fallback, cancellationToken);
}

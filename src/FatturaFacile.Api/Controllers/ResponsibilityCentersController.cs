// <copyright file="ResponsibilityCentersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ResponsibilityCenters;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.ResponsibilityCenters;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Responsibility centers and their profit and loss (module "responsibility_centers").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ResponsibilityCenterRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ResponsibilityCentersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the centers; "q", "center_type", "is_active" and "parent_id" filter them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "responsibility-centers.index")]
    [ModuleAccess(ResponsibilityCenterRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ResponsibilityCenterDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        bool? active = bool.TryParse(query.ReadText("is_active"), out var flag) ? flag : null;
        var list = new ListResponsibilityCentersQuery(
            GridRequestReader.Read(Request.Query),
            query.ReadText("q"),
            query.ReadText("center_type"),
            active,
            query.ReadGuid("parent_id"));
        var result = await mediator.Send(list, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await MessageAsync("listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a center. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "responsibility-centers.store")]
    [ModuleAccess(ResponsibilityCenterRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ResponsibilityCenterDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveResponsibilityCenterCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ResponsibilityCenterPayload.CenterAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("center_saved", "The responsibility center was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>The types, rules, cost centers, companies and currencies of the screens.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dictionary", Name = "responsibility-centers.dictionary")]
    [ModuleAccess(ResponsibilityCenterRoutes.Module)]
    [ProducesResponseType<ApiResponse<ResponsibilityCenterLookupsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dictionary(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetResponsibilityCenterLookupsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The hierarchy of the centers.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("tree", Name = "responsibility-centers.tree")]
    [ModuleAccess(ResponsibilityCenterRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ResponsibilityCenterNodeDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Tree(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetResponsibilityCenterTreeQuery(), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The profit and loss of every center; "from" and "to" give the period, the current year by default.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("pnl-overview", Name = "responsibility-centers.pnl-overview")]
    [ModuleAccess(ResponsibilityCenterRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CenterScorecardDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Overview(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(new GetPnlOverviewQuery(query.ReadDate("from"), query.ReadDate("to")), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>A center.</summary>
    /// <param name="id">The center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "responsibility-centers.show")]
    [ModuleAccess(ResponsibilityCenterRoutes.Module)]
    [ProducesResponseType<ApiResponse<ResponsibilityCenterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetResponsibilityCenterQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a center; a field that is not sent keeps its value.</summary>
    /// <param name="id">The center.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "responsibility-centers.update")]
    [ModuleAccess(ResponsibilityCenterRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ResponsibilityCenterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveResponsibilityCenterCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ResponsibilityCenterPayload.CenterAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("center_saved", "The responsibility center was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a center without children and transfers.</summary>
    /// <param name="id">The center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "responsibility-centers.destroy")]
    [ModuleAccess(ResponsibilityCenterRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteResponsibilityCenterCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("center_deleted", "The responsibility center was deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>The profit and loss of a center and of its direct children.</summary>
    /// <param name="id">The center.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/pnl", Name = "responsibility-centers.pnl")]
    [ModuleAccess(ResponsibilityCenterRoutes.Module)]
    [ProducesResponseType<ApiResponse<CenterPnlDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pnl(Guid id, CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(new GetCenterPnlQuery(id, query.ReadDate("from"), query.ReadDate("to")), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(ResponsibilityCenterRoutes.Messages + key, fallback, cancellationToken);
}

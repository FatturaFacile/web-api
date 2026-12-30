// <copyright file="BusinessIntelligenceDashboardsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BusinessIntelligence;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Dashboards, their layout and the removal of widgets.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(BusinessIntelligenceRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BusinessIntelligenceDashboardsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The dashboards the caller can open ("search" matches the name).</summary>
    /// <param name="search">A part of the name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dashboards", Name = "business-intelligence.dashboards.index")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DashboardDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery] string? search, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDashboardsQuery(GridRequestReader.Read(Request.Query), search), cancellationToken).ConfigureAwait(false);
        return result.IsValues
            ? Ok(ApiResponse.Values(result.Values!))
            : Ok(ApiResponse.Paged(result.Page!, await MessageAsync("dashboardsListed", "Dashboards retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Creates an empty dashboard. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dashboards", Name = "business-intelligence.dashboards.store")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DashboardDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateDashboardCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DashboardPayload.ReadCreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("dashboardCreated", "Dashboard created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>A dashboard with its widgets.</summary>
    /// <param name="id">The dashboard.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dashboards/{id:guid}", Name = "business-intelligence.dashboards.show")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module)]
    [ProducesResponseType<ApiResponse<DashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDashboardQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("dashboardLoaded", "Dashboard retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes the sent properties of a dashboard (owner or edit access).</summary>
    /// <param name="id">The dashboard.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("dashboards/{id:guid}", Name = "business-intelligence.dashboards.update")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateDashboardCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DashboardPayload.ReadUpdateAsync(body, id, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("dashboardUpdated", "Dashboard updated", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes a dashboard with its widgets and shares (owner or administrator).</summary>
    /// <param name="id">The dashboard.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("dashboards/{id:guid}", Name = "business-intelligence.dashboards.destroy")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteDashboardCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Saves the grid: widgets move and resize together, without overlaps.</summary>
    /// <param name="id">The dashboard.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("dashboards/{id:guid}/layout", Name = "business-intelligence.dashboards.layout")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Layout(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveDashboardLayoutCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DashboardPayload.ReadLayoutAsync(body, id, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("layoutSaved", "Layout saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Removes a widget (whoever can change its dashboard).</summary>
    /// <param name="id">The widget.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("widgets/{id:guid}", Name = "business-intelligence.widgets.destroy")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> DestroyWidget(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteWidgetCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(BusinessIntelligenceRoutes.Messages + key, fallback, cancellationToken);
}

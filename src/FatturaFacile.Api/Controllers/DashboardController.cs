// <copyright file="DashboardController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Dashboard;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Dashboard;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The dashboard builder of the signed-in user (Laravel "DashboardBuilderController"): the catalogue of widgets, their
/// data and the personal layout. Every authenticated user of the tenant may use it.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[Authorize]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/dashboard")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class DashboardController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Reads the headline figures of the company: revenue, receivables and number of invoices.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the figures.</returns>
    [HttpGet("kpi-summary", Name = "dashboard.kpi-summary")]
    [ProducesResponseType<ApiResponse<KpiSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> KpiSummary(CancellationToken cancellationToken)
    {
        var summary = await mediator.Send(new GetKpiSummaryQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dashboard.messages.kpi_summary_retrieved", "Dashboard KPI summary retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, message));
    }

    /// <summary>Lists the widgets that can be placed on the dashboard.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The catalogue with the settings of every widget.</returns>
    [HttpGet("available-widgets", Name = "dashboard.available-widgets")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WidgetDescriptorDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> AvailableWidgets(CancellationToken cancellationToken)
    {
        var widgets = await mediator.Send(new ListAvailableWidgetsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dashboard.messages.widgets_retrieved", "Widgets retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(widgets, message));
    }

    /// <summary>Computes the data of the widgets.</summary>
    /// <param name="widgets">The comma separated widget identifiers; the widgets of the layout when missing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data of every widget, an error text in place of the data of a widget that failed.</returns>
    [HttpGet("data", Name = "dashboard.data")]
    [ProducesResponseType<ApiResponse<DashboardDataDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Data([FromQuery] string? widgets, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetDashboardDataQuery(widgets), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dashboard.messages.data_retrieved", "Dashboard data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }

    /// <summary>Shows the layout of the user; the default one when none was saved.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The layout.</returns>
    [HttpGet("layout", Name = "dashboard.layout")]
    [ProducesResponseType<ApiResponse<DashboardLayoutDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowLayout(CancellationToken cancellationToken)
    {
        var layout = await mediator.Send(new GetDashboardLayoutQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dashboard.messages.layout_retrieved", "Dashboard layout retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(layout, message));
    }

    /// <summary>Saves the layout of the user. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body with the "widgets_layout" and the optional "name".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved layout.</returns>
    [HttpPut("layout", Name = "dashboard.layout.update")]
    [ProducesResponseType<ApiResponse<DashboardLayoutDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateLayout([FromBody] JsonElement body, [FromServices] IValidator<SaveDashboardLayoutCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DashboardPayload.SaveAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var layout = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dashboard.messages.layout_updated", "Dashboard layout updated successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(layout, message));
    }

    /// <summary>Restores the default layout. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The default layout.</returns>
    [HttpPost("layout/reset", Name = "dashboard.layout.reset")]
    [ProducesResponseType<ApiResponse<DashboardLayoutDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ResetLayout(CancellationToken cancellationToken)
    {
        var layout = await mediator.Send(new ResetDashboardLayoutCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dashboard.messages.layout_reset", "Dashboard layout reset successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(layout, message));
    }
}

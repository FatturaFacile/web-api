// <copyright file="KpiDashboardsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.KpiDashboards;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.KpiDashboards;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The executive and role-based KPI cockpits.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(KpiDashboardRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class KpiDashboardsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Computes a role cockpit under the global filters.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cockpit.</returns>
    [HttpGet("cockpit", Name = "getKpiCockpit")]
    [ModuleAccess(KpiDashboardRoutes.Module)]
    [ProducesResponseType<ApiResponse<KpiCockpitDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Cockpit(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var result = await mediator
            .Send(new GetKpiCockpitQuery(KpiQueryPayload.Filter(Request.Query), reader.ReadText("role"), reader.ReadText("dashboard_id")), cancellationToken)
            .ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>Lists the source documents behind a figure, or exports them as CSV.</summary>
    /// <param name="kpi">The indicator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents.</returns>
    [HttpGet("drill-down/{kpi}", Name = "drillDownKpi")]
    [ModuleAccess(KpiDashboardRoutes.Module)]
    [ProducesResponseType<ApiResponse<KpiDrillDownDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> DrillDown(string kpi, CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var result = await mediator
            .Send(
                new DrillDownKpiQuery(
                    kpi,
                    KpiQueryPayload.Filter(Request.Query),
                    KpiQueryPayload.Segment(Request.Query),
                    reader.ReadInt("page"),
                    reader.ReadInt("per_page"),
                    reader.ReadText("export")),
                cancellationToken)
            .ConfigureAwait(false);
        return result.Csv is { } file
            ? File(file.ToArray(), "text/csv; charset=UTF-8", $"kpi-{result.Page.KpiCode}.csv")
            : Ok(ApiResponse.Success(result.Page));
    }

    /// <summary>Lists the indicators a widget can show.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The catalog.</returns>
    [HttpGet("catalog", Name = "listKpiCatalog")]
    [ModuleAccess(KpiDashboardRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<KpiCatalogEntryDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Catalog(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListKpiCatalogQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Saves the caller's own cockpit layout.</summary>
    /// <param name="body">The layout.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved cockpit.</returns>
    [HttpPost("layout", Name = "saveKpiLayout")]
    [ModuleAccess(KpiDashboardRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<KpiLayoutDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SaveLayout(
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveKpiLayoutCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await KpiLayoutPayload.ReadAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("layout_saved", "Layout saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Asks for the figures to be rebuilt; requests close together are folded into one.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("cubes/refresh", Name = "refreshKpiCubes")]
    [ModuleAccess(KpiDashboardRoutes.AdminModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<KpiCubeRefreshDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> RefreshCubes(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new RefreshKpiCubesCommand(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Lists the threshold rules and the latest breaches.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules and alerts.</returns>
    [HttpGet("alerts", Name = "listKpiAlerts")]
    [ModuleAccess(KpiDashboardRoutes.AdminModule)]
    [ProducesResponseType<ApiResponse<KpiAlertsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Alerts(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListKpiAlertsQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Creates or updates a threshold rule.</summary>
    /// <param name="body">The rule to save.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    [HttpPost("alerts", Name = "configureKpiAlert")]
    [ModuleAccess(KpiDashboardRoutes.AdminModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<KpiThresholdRuleDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> ConfigureAlert(
        [FromBody] JsonElement body,
        [FromServices] IValidator<ConfigureKpiAlertCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await KpiAlertPayload.ReadAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("threshold_saved", "Threshold saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Acknowledges a breach.</summary>
    /// <param name="id">The alert.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The alert state.</returns>
    [HttpPost("alerts/{id:guid}/acknowledge", Name = "acknowledgeKpiAlert")]
    [ModuleAccess(KpiDashboardRoutes.AdminModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<KpiAcknowledgementDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Acknowledge(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AcknowledgeKpiAlertCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("alert_acknowledged", "Alert acknowledged", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(KpiDashboardRoutes.Messages + key, fallback, cancellationToken);
}

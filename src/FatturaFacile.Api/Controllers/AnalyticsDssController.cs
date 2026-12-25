// <copyright file="AnalyticsDssController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AnalyticsDss;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.AnalyticsDss;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>Executive decision support: scorecard, profitability, variance, simulation, drill-down and board pack.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(AnalyticsDssRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AnalyticsDssController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The balanced scorecard, alerts and cash conversion cycle.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("overview", Name = "analytics-dss.overview")]
    [ModuleAccess(AnalyticsDssRoutes.Module)]
    [ProducesResponseType<ApiResponse<DssOverviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Overview(CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetDssOverviewQuery(AnalyticsDssPayload.Filter(Request.Query)), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>The profitability matrix with its Pareto cut-off and whale curve.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("profitability-matrix", Name = "analytics-dss.profitability")]
    [ModuleAccess(AnalyticsDssRoutes.Module)]
    [ProducesResponseType<ApiResponse<DssMatrixDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Profitability(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new GetDssMatrixQuery(AnalyticsDssPayload.Filter(Request.Query), reader.ReadText("dimension"), reader.ReadInt("limit"));
        return await LoadedAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The variance bridge from the baseline to the actual.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("variance-bridge", Name = "analytics-dss.variance-bridge")]
    [ModuleAccess(AnalyticsDssRoutes.Module)]
    [ProducesResponseType<ApiResponse<DssBridgeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> VarianceBridge(CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetDssBridgeQuery(AnalyticsDssPayload.Filter(Request.Query)), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>The ledger records behind an indicator.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("drill-down", Name = "analytics-dss.drill-down")]
    [ModuleAccess(AnalyticsDssRoutes.Module)]
    [ProducesResponseType<ApiResponse<DssDrillDownDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DrillDown(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new GetDssDrillDownQuery(
            AnalyticsDssPayload.Filter(Request.Query),
            reader.ReadText("metric"),
            reader.ReadText("entity_type"),
            reader.ReadText("entity_id"),
            reader.ReadInt("page"),
            reader.ReadInt("per_page"));
        return await LoadedAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The legal entities that can be selected.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("legal-entities", Name = "analytics-dss.legal-entities")]
    [ModuleAccess(AnalyticsDssRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DssLegalEntityDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> LegalEntities(CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new ListDssLegalEntitiesQuery(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Simulates a what-if scenario; nothing is stored.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("simulate", Name = "analytics-dss.simulate")]
    [ModuleAccess(AnalyticsDssRoutes.SimulateModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DssSimulationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Simulate([FromBody] JsonElement? body, CancellationToken cancellationToken)
    {
        var query = AnalyticsDssPayload.Simulation(JsonBody.OrEmpty(body));
        return await LoadedAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Downloads the board pack as PDF or XLSX.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpPost("export-board-pack", Name = "analytics-dss.export-board-pack")]
    [ModuleAccess(AnalyticsDssRoutes.ExportModule, ModuleAccessLevel.Write)]
    [EnableRateLimiting(RateLimitingSettings.DssExportPolicy)]
    [Produces("application/pdf", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> ExportBoardPack([FromBody] JsonElement? body, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(AnalyticsDssPayload.Export(JsonBody.OrEmpty(body)), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.MimeType, file.FileName);
    }

    /// <summary>Compares the analytical figures with the ledger.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("admin/reconciliation", Name = "analytics-dss.admin.reconciliation")]
    [ModuleAccess(AnalyticsDssRoutes.AdminModule)]
    [ProducesResponseType<ApiResponse<DssReconciliationDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Reconciliation(CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetDssReconciliationQuery(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Consolidates the analytical figures and reconciles them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("admin/consolidate", Name = "analytics-dss.admin.consolidate")]
    [ModuleAccess(AnalyticsDssRoutes.AdminModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DssConsolidationDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Consolidate(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ConsolidateDssCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(AnalyticsDssRoutes.Messages + "consolidated", "Data mart consolidated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> LoadedAsync<T>(T result, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(AnalyticsDssRoutes.Messages + "loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

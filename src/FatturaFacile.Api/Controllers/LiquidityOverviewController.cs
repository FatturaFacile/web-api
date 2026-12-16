// <copyright file="LiquidityOverviewController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.LiquidityPlanning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.LiquidityPlanning.Forecast;
using FatturaFacile.Application.LiquidityPlanning.Overview;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The rolling cash forecast with its what-if scenario and crisis indicators, and the board and bank report with its exports,
/// module "liquidity_planning". The scenario comes from the saved scenario in "scenario_id", overridden by the ad-hoc levers
/// "levers[name]".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/liquidity-planning")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LiquidityOverviewController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = LiquiditySettingsController.Module;

    /// <summary>Gets the rolling forecast: daily and weekly projections over 180 days in three reliability tiers, the 30, 60, 90 and 180 day summaries, DSCR, capital, PFN and liquidity indicators, for the baseline and the scenario.</summary>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overview.</returns>
    [HttpGet("overview", Name = "liquidity-planning.overview")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<OverviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Overview([FromServices] IValidator<GetOverviewQuery> validator, CancellationToken cancellationToken)
    {
        var query = await LiquidityPlanningPayload.OverviewAsync(Request.Query, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.overview", "Liquidity forecast", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets the board and bank report: the overview and the EBA aligned sections.</summary>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpGet("report", Name = "liquidity-planning.report")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Report([FromServices] IValidator<GetReportQuery> validator, CancellationToken cancellationToken)
    {
        var query = await LiquidityPlanningPayload.OverviewAsync(Request.Query, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.report", "Board and bank report", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the board and bank report as a PDF.</summary>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file "liquidity-report-{date}.pdf".</returns>
    [HttpGet("report/pdf", Name = "liquidity-planning.report.pdf")]
    [ModuleAccess(Module)]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReportPdf([FromServices] IValidator<ExportReportPdfQuery> validator, CancellationToken cancellationToken)
    {
        var query = await LiquidityPlanningPayload.OverviewAsync(Request.Query, validator, cancellationToken).ConfigureAwait(false);
        return Download(await mediator.Send(query, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Downloads the forecast and simulation data as an Excel workbook.</summary>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The workbook "liquidity-forecast-{date}.xlsx".</returns>
    [HttpGet("export/xlsx", Name = "liquidity-planning.export.xlsx")]
    [ModuleAccess(Module)]
    [Produces("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExportXlsx([FromServices] IValidator<ExportForecastXlsxQuery> validator, CancellationToken cancellationToken)
    {
        var query = await LiquidityPlanningPayload.OverviewAsync(Request.Query, validator, cancellationToken).ConfigureAwait(false);
        return Download(await mediator.Send(query, cancellationToken).ConfigureAwait(false));
    }

    private FileContentResult Download(LiquidityFileDto file)
    {
        Response.Headers.CacheControl = "no-store, max-age=0";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}

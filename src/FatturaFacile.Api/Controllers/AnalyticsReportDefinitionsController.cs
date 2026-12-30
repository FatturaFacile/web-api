// <copyright file="AnalyticsReportDefinitionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Analytics;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Analytics;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Saved analytics reports (module "analytics").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(AnalyticsRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AnalyticsReportDefinitionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Own and shared saved reports.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("report-definitions", Name = "analytics.report-definitions.index")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ReportDefinitionDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var request = new ListReportDefinitionsQuery(GridRequestReader.Read(Request.Query, GridRequest.MaxPerPage));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return result.IsValues
            ? Ok(ApiResponse.Values(result.Values!))
            : Ok(ApiResponse.Paged(result.Page!, await MessageAsync("reportsListed", "Saved reports retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Saves a report. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("report-definitions", Name = "analytics.report-definitions.store")]
    [ModuleAccess(AnalyticsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReportDefinitionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveReportDefinitionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ReportDefinitionPayload.ReadAsync(body, id: null, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("reportSaved", "Report definition saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>A saved report.</summary>
    /// <param name="id">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("report-definitions/{id:guid}", Name = "analytics.report-definitions.show")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<ReportDefinitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetReportDefinitionQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("reportLoaded", "Report definition retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a saved report (owner or administrator).</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("report-definitions/{id:guid}", Name = "analytics.report-definitions.update")]
    [ModuleAccess(AnalyticsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReportDefinitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveReportDefinitionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ReportDefinitionPayload.ReadAsync(body, id, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("reportUpdated", "Report definition updated", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes a saved report (owner or administrator).</summary>
    /// <param name="id">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("report-definitions/{id:guid}", Name = "analytics.report-definitions.destroy")]
    [ModuleAccess(AnalyticsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteReportDefinitionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("reportDeleted", "Report definition deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Calculates a saved report as of today.</summary>
    /// <param name="id">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("report-definitions/{id:guid}/run", Name = "analytics.report-definitions.run")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<KpiReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Run(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RunReportDefinitionQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("reportCalculated", "Report calculated", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>CSV of a saved report as of today.</summary>
    /// <param name="id">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("report-definitions/{id:guid}/export", Name = "analytics.report-definitions.export")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [Produces("text/csv")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RunReportDefinitionQuery(id), cancellationToken).ConfigureAwait(false);
        return File(AnalyticsCsv.Summary(result).ToArray(), "text/csv; charset=UTF-8", $"report-{id}.csv");
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(AnalyticsRoutes.Messages + key, fallback, cancellationToken);
}

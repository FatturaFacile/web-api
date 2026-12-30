// <copyright file="AnalyticsExportSchedulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Analytics;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Analytics.Schedules;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Export schedules and the execution log (module "analytics").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(AnalyticsRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AnalyticsExportSchedulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The schedules the caller sees.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("export-schedules", Name = "analytics.export-schedules.index")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExportScheduleDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListExportSchedulesQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("schedulesListed", "Schedules retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Creates a schedule. A cron request answers with the schedule and the new webhook secret, a dated one with the
    /// schedule. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("export-schedules", Name = "analytics.export-schedules.store")]
    [ModuleAccess(AnalyticsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExportScheduleOutcomeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveExportScheduleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SchedulePayload.SaveAsync(body, id: null, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("scheduleSaved", "Schedule saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(
            StatusCodes.Status201Created,
            command.Input.IsCron ? ApiResponse.Created(result, message) : ApiResponse.Created(result.Schedule, message));
    }

    /// <summary>The next five runs of a cron expression.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("export-schedules/cron-preview", Name = "analytics.export-schedules.cron-preview")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<CronPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> CronPreview([FromBody] JsonElement body, [FromServices] IValidator<PreviewCronQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewCronQuery(reader.ReadString(body, "cron_expression").Value, reader.ReadString(body, "timezone").Value);
        var checkedQuery = await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(checkedQuery, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("cronPreviewed", "Next runs calculated", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>One schedule.</summary>
    /// <param name="id">The schedule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("export-schedules/{id:guid}", Name = "analytics.export-schedules.show")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<ExportScheduleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetExportScheduleQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("scheduleLoaded", "Schedule retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a schedule.</summary>
    /// <param name="id">The schedule.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("export-schedules/{id:guid}", Name = "analytics.export-schedules.update")]
    [ModuleAccess(AnalyticsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExportScheduleOutcomeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveExportScheduleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SchedulePayload.SaveAsync(body, id, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("scheduleUpdated", "Schedule updated", cancellationToken).ConfigureAwait(false);
        return Ok(command.Input.IsCron ? ApiResponse.Success(result, message) : ApiResponse.Success(result.Schedule, message));
    }

    /// <summary>Deletes a schedule.</summary>
    /// <param name="id">The schedule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("export-schedules/{id:guid}", Name = "analytics.export-schedules.destroy")]
    [ModuleAccess(AnalyticsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteExportScheduleCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("scheduleDeleted", "Schedule deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Runs a schedule now, with the permissions of its owner.</summary>
    /// <param name="id">The schedule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("export-schedules/{id:guid}/run", Name = "analytics.export-schedules.run")]
    [ModuleAccess(AnalyticsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExportScheduleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Run(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RunExportScheduleCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("scheduleRun", "Schedule executed", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The latest hundred exports.</summary>
    /// <param name="designedReportId">The report filter.</param>
    /// <param name="scheduleId">The schedule filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("execution-logs", Name = "analytics.execution-logs.index")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExportRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Logs(
        [FromQuery(Name = "designed_report_id")] string? designedReportId,
        [FromQuery(Name = "schedule_id")] string? scheduleId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListExportRunsQuery(designedReportId, scheduleId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("logsListed", "Execution log retrieved", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(AnalyticsRoutes.Messages + key, fallback, cancellationToken);
}

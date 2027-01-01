// <copyright file="CrmReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Forecasting;
using FatturaFacile.Application.Crm.Reports;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Sales reports and forecasts.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "crm";

    /// <summary>Reports the open deals by stage and owner.</summary>
    /// <param name="from">The first expected closing day.</param>
    /// <param name="to">The last expected closing day.</param>
    /// <param name="ownerUserId">The owner.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpGet("reports/pipeline")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Pipeline([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery(Name = "owner_user_id")] Guid? ownerUserId, CancellationToken cancellationToken) =>
        await RetrievedAsync(await mediator.Send(new GetCrmPipelineReportQuery(from, to, ownerUserId), cancellationToken).ConfigureAwait(false), "report", cancellationToken).ConfigureAwait(false);

    /// <summary>Reports the conversion of leads and deals.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpGet("reports/conversion")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Conversion([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken cancellationToken) =>
        await RetrievedAsync(await mediator.Send(new GetCrmConversionReportQuery(from, to), cancellationToken).ConfigureAwait(false), "report", cancellationToken).ConfigureAwait(false);

    /// <summary>Reports the activities of a period.</summary>
    /// <param name="from">The first due day.</param>
    /// <param name="to">The last due day.</param>
    /// <param name="assignedUserId">The assignee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpGet("reports/activities")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Activities([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery(Name = "assigned_user_id")] Guid? assignedUserId, CancellationToken cancellationToken) =>
        await RetrievedAsync(await mediator.Send(new GetCrmActivityReportQuery(from, to, assignedUserId), cancellationToken).ConfigureAwait(false), "report", cancellationToken).ConfigureAwait(false);

    /// <summary>Builds the forecast dashboard.</summary>
    /// <param name="granularity">"month" or "quarter".</param>
    /// <param name="year">The year.</param>
    /// <param name="quarter">The quarter.</param>
    /// <param name="month">The month.</param>
    /// <param name="pipelineId">The pipeline.</param>
    /// <param name="ownerUserId">The representative.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    [HttpGet("forecasts/dashboard")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The query string filters.")]
    [ModuleAccess(Module)]
    [ProducesResponseType<CrmForecastDashboardDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dashboard(
        [FromQuery] string? granularity,
        [FromQuery] int? year,
        [FromQuery] int? quarter,
        [FromQuery] int? month,
        [FromQuery(Name = "pipeline_id")] Guid? pipelineId,
        [FromQuery(Name = "owner_user_id")] Guid? ownerUserId,
        CancellationToken cancellationToken)
    {
        var query = new GetCrmForecastDashboardQuery { Granularity = granularity, Year = year, Quarter = quarter, Month = month, PipelineId = pipelineId, OwnerUserId = ownerUserId };
        return Ok(await mediator.Send(query, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Lists the saved forecasts.</summary>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The forecasts.</returns>
    [HttpGet("forecasts")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListForecasts([FromQuery] string? period, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmForecastsQuery(GridRequestReader.Read(Request.Query), period), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("retrieved", "forecast", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Computes and saves the forecast of a period.</summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The forecast.</returns>
    [HttpPost("forecasts/generate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Generate([FromBody] System.Text.Json.JsonElement command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(Application.Crm.Common.CrmBody.Read<GenerateCrmForecastCommand>(command), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", "forecast", cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/forecasts/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Freezes a forecast.</summary>
    /// <param name="id">The forecast.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the forecast.</returns>
    [HttpPost("forecasts/{id:guid}/lock")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Lock(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new LockCrmForecastCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", "forecast", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> RetrievedAsync<T>(T result, string resource, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(result, await messages.ForResourceAsync("retrieved", resource, cancellationToken).ConfigureAwait(false)));
}

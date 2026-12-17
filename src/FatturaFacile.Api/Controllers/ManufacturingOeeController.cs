// <copyright file="ManufacturingOeeController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ShopControl;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.ShopControl.Oee;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Overall equipment effectiveness and the execution logs behind it.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/manufacturing/oee")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ManufacturingOeeController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "manufacturing";

    /// <summary>The effectiveness of a period with targets, losses and telemetry.</summary>
    /// <param name="workCenterId">The work center.</param>
    /// <param name="machineCenterId">The machine.</param>
    /// <param name="fromDatetime">The start.</param>
    /// <param name="toDatetime">The end.</param>
    /// <param name="granularity">The granularity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("summary", Name = "manufacturing.oee.summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<OeeReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Summary([FromQuery(Name = "work_center_id")] string? workCenterId, [FromQuery(Name = "machine_center_id")] string? machineCenterId, [FromQuery(Name = "from_datetime")] string? fromDatetime, [FromQuery(Name = "to_datetime")] string? toDatetime, [FromQuery(Name = "granularity")] string? granularity, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOeeReportQuery { WorkCenterId = workCenterId, MachineCenterId = machineCenterId, From = fromDatetime, To = toDatetime, Granularity = granularity, WithSeries = false }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.oee", "OEE", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The effectiveness by hour, shift, day, week or month.</summary>
    /// <param name="workCenterId">The work center.</param>
    /// <param name="machineCenterId">The machine.</param>
    /// <param name="fromDatetime">The start.</param>
    /// <param name="toDatetime">The end.</param>
    /// <param name="granularity">The granularity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("timeseries", Name = "manufacturing.oee.timeseries")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<OeeReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Timeseries([FromQuery(Name = "work_center_id")] string? workCenterId, [FromQuery(Name = "machine_center_id")] string? machineCenterId, [FromQuery(Name = "from_datetime")] string? fromDatetime, [FromQuery(Name = "to_datetime")] string? toDatetime, [FromQuery(Name = "granularity")] string? granularity, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOeeReportQuery { WorkCenterId = workCenterId, MachineCenterId = machineCenterId, From = fromDatetime, To = toDatetime, Granularity = granularity, WithSeries = true }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.oee_series", "OEE time series", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records a production execution log.</summary>
    /// <param name="body">The log.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("logs", Name = "manufacturing.oee.logs.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductionOeeLogDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreLog([FromBody] JsonElement body, [FromServices] IValidator<RecordOeeLogCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShopControlPayload.OeeLogAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.oee_log_saved", "Execution log recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}

// <copyright file="CmmsTelemetryController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Cmms;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Cmms.Meters;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Ingestion of the meter readings of IoT gateways and MES systems.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/cmms/telemetry")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CmmsTelemetryController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "cmms";

    /// <summary>Receives one reading.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("readings", Name = "cmms.telemetry.ingest")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsReadingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ingest([FromBody] JsonElement body, [FromServices] IValidator<IngestTelemetryReadingCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CmmsPayload.Telemetry(body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.reading_saved", "Reading recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Receives a batch of readings.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("readings/batch", Name = "cmms.telemetry.batch")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TelemetryBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Batch([FromBody] JsonElement body, [FromServices] IValidator<IngestTelemetryBatchCommand> validator, CancellationToken cancellationToken)
    {
        var batch = await mediator.Send(CmmsPayload.Batch(body, validator), cancellationToken).ConfigureAwait(false);
        var results = new List<TelemetryItemDto>(batch.Results.Count);
        foreach (var item in batch.Results)
        {
            results.Add(item.Code is { } code
                ? item with { Error = await messages.TranslateAsync("problems." + code, item.Error!, cancellationToken).ConfigureAwait(false) }
                : item);
        }

        var message = await messages.TranslateAsync("cmms.message.batch_processed", "Batch processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch with { Results = results }, message));
    }
}

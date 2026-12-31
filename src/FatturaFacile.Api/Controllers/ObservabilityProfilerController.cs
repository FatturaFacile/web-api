// <copyright file="ObservabilityProfilerController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Observability;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Observability;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The performance profiler; platform administrators only.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ObservabilityRoutes.Admin + "/profiler")]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public sealed class ObservabilityProfilerController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The slowest and repeated statements.</summary>
    /// <param name="hours">The window in hours.</param>
    /// <param name="limit">The most rows.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("slow-queries", Name = "admin.observability.profiler.slow-queries")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SlowQueryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SlowQueries([FromQuery] string? hours, [FromQuery] string? limit, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSlowQueriesQuery(new ProfilerWindow(hours, limit)), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("listed", "Records retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The slowest routes with percentiles.</summary>
    /// <param name="hours">The window in hours.</param>
    /// <param name="limit">The most rows.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("slow-endpoints", Name = "admin.observability.profiler.slow-endpoints")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SlowEndpointDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SlowEndpoints([FromQuery] string? hours, [FromQuery] string? limit, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSlowEndpointsQuery(new ProfilerWindow(hours, limit)), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("listed", "Records retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The statement statistics of PostgreSQL.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("statements", Name = "admin.observability.profiler.statements")]
    [ProducesResponseType<ApiResponse<StatementReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Statements(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetStatementsQuery(), cancellationToken).ConfigureAwait(false);
        if (result.Reason is { } reason)
        {
            result = result with { Hint = await messages.TranslateAsync("observability.hints." + reason, "Statement statistics are not available.", cancellationToken).ConfigureAwait(false) };
        }

        return Ok(ApiResponse.Success(result, await TextAsync("loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The database time share of each company.</summary>
    /// <param name="hours">The window in hours.</param>
    /// <param name="limit">The most rows.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("noisy-neighbors", Name = "admin.observability.profiler.noisy-neighbors")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NoisyNeighborDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> NoisyNeighbors([FromQuery] string? hours, [FromQuery] string? limit, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNoisyNeighborsQuery(new ProfilerWindow(hours, limit)), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("listed", "Records retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The profiler thresholds.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settings", Name = "admin.observability.profiler.settings.show")]
    [ProducesResponseType<ApiResponse<ProfilerSettings>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Settings(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProfilerSettingsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes the thresholds. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="command">The changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("settings", Name = "admin.observability.profiler.settings.update")]
    [ProducesResponseType<ApiResponse<ProfilerSettings>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> UpdateSettings([FromBody] UpdateProfilerSettingsCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("saved", "The observability settings were saved.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("observability.messages." + key, fallback, cancellationToken);
}

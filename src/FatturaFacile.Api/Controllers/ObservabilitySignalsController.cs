// <copyright file="ObservabilitySignalsController.cs" company="Fattura Facile">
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

/// <summary>Golden signals, explorer and service level objectives; platform administrators only.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ObservabilityRoutes.Admin)]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public sealed class ObservabilitySignalsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Latency, traffic, errors and saturation of a window with a time series.</summary>
    /// <param name="windowMinutes">The window, 60 by default.</param>
    /// <param name="points">The steps, 30 by default.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("golden-signals", Name = "admin.observability.golden-signals")]
    [ProducesResponseType<ApiResponse<GoldenSignalsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GoldenSignals([FromQuery(Name = "window_minutes")] string? windowMinutes, [FromQuery] string? points, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGoldenSignalsQuery(windowMinutes, points), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Searches sampled requests, their statements and their technical errors.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("explorer", Name = "admin.observability.explorer")]
    [ProducesResponseType<ApiResponse<TraceExplorerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Explorer([FromQuery] TraceExplorerParameters filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ExplorerCoreAsync(filters, cancellationToken);
    }

    /// <summary>The indicators, objectives and error budget of every core component.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("slo", Name = "admin.observability.slo.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SloReportDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Slo(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSloReportQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Sets the objective of a component. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="component">The component.</param>
    /// <param name="command">The objective.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("slo/{component}", Name = "admin.observability.slo.update")]
    [ProducesResponseType<ApiResponse<SloReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> UpdateSlo(string component, [FromBody] UpdateSloObjectiveCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return UpdateSloCoreAsync(component, command, cancellationToken);
    }

    private async Task<IActionResult> ExplorerCoreAsync(TraceExplorerParameters filters, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(filters.ToQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    private async Task<IActionResult> UpdateSloCoreAsync(string component, UpdateSloObjectiveCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command with { Component = component }, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("saved", "The observability settings were saved.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("observability.messages." + key, fallback, cancellationToken);
}

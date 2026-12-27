// <copyright file="ObservabilityConnectorsController.cs" company="Fattura Facile">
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
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The institutional connectors; platform administrators only.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ObservabilityRoutes.Admin + "/connectors")]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public sealed class ObservabilityConnectorsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Every connector with its technical details.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "admin.observability.connectors.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConnectorDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListConnectorsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("listed", "Records retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The individual probes of a connector.</summary>
    /// <param name="key">The connector.</param>
    /// <param name="hours">The window in hours.</param>
    /// <param name="limit">The most rows.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{key}/history", Name = "admin.observability.connectors.history")]
    [ProducesResponseType<ApiResponse<ConnectorHistoryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> History(string key, [FromQuery] string? hours, [FromQuery] string? limit, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetConnectorHistoryQuery(key, new ProfilerWindow(hours, limit)), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Probes one or all connectors now.</summary>
    /// <param name="body">The connector, or nothing for all.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("probe", Name = "admin.observability.connectors.probe")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConnectorDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Probe([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ProbeConnectorsBody? body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ProbeConnectorsCommand(body?.Key), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("probed", "The institutional connectors were checked.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Puts a connector in or out of maintenance, announced to every company.</summary>
    /// <param name="key">The connector.</param>
    /// <param name="body">The maintenance.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated connector.</returns>
    [HttpPut("{key}/maintenance", Name = "admin.observability.connectors.maintenance")]
    [ProducesResponseType<ApiResponse<ConnectorDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Maintenance(string key, [FromBody] ConnectorMaintenanceBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return MaintenanceCoreAsync(key, body, cancellationToken);
    }

    private async Task<IActionResult> MaintenanceCoreAsync(string key, ConnectorMaintenanceBody body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SetConnectorMaintenanceCommand(key, body.Maintenance, body.Message), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("saved", "The observability settings were saved.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("observability.messages." + key, fallback, cancellationToken);
}

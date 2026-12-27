// <copyright file="ObservabilityIncidentsController.cs" company="Fattura Facile">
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
using FatturaFacile.Domain.Observability;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Alert incidents; platform administrators only.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ObservabilityRoutes.Admin + "/incidents")]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public sealed class ObservabilityIncidentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The newest incidents.</summary>
    /// <param name="status">active, open, acknowledged or resolved.</param>
    /// <param name="severity">The severity.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "admin.observability.incidents.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AlertIncidentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery] string? status, [FromQuery] string? severity, [FromQuery(Name = "tenant_id")] string? tenantId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListIncidentsQuery(status, severity, tenantId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("listed", "Records retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Acknowledges an open incident.</summary>
    /// <param name="id">The incident.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/acknowledge", Name = "admin.observability.incidents.acknowledge")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Acknowledge(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new ChangeIncidentStatusCommand(id, IncidentStatuses.Acknowledged), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, await TextAsync("saved", "The observability settings were saved.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Resolves an incident by hand.</summary>
    /// <param name="id">The incident.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/resolve", Name = "admin.observability.incidents.resolve")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Resolve(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new ChangeIncidentStatusCommand(id, IncidentStatuses.Resolved), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, await TextAsync("saved", "The observability settings were saved.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Shows or hides an incident on the public status page.</summary>
    /// <param name="id">The incident.</param>
    /// <param name="command">The publication.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}/publication", Name = "admin.observability.incidents.publish")]
    [ProducesResponseType<ApiResponse<AlertIncidentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Publish(Guid id, [FromBody] PublishIncidentCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return PublishCoreAsync(id, command, cancellationToken);
    }

    private async Task<IActionResult> PublishCoreAsync(Guid id, PublishIncidentCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command with { Id = id }, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("saved", "The observability settings were saved.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("observability.messages." + key, fallback, cancellationToken);
}

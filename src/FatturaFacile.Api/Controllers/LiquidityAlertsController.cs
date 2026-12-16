// <copyright file="LiquidityAlertsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.LiquidityPlanning.Alerts;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The crisis early-warning alerts: history, acknowledgement and resolution, module "liquidity_planning".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/liquidity-planning/alerts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LiquidityAlertsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = LiquiditySettingsController.Module;

    /// <summary>Lists the alert history, newest first, up to 200 alerts.</summary>
    /// <param name="status">Filters by status: open, acknowledged or resolved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The alerts.</returns>
    [HttpGet(Name = "liquidity-planning.alerts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LiquidityAlertDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery] string? status, CancellationToken cancellationToken)
    {
        var query = new ListAlertsQuery { Status = string.IsNullOrWhiteSpace(status) ? default : new Optional<string?>(status.Trim()) };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.alerts", "Liquidity alerts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Evaluates the early-warning conditions now: raises, refreshes and resolves the alerts of the baseline forecast and sends the notifications due (dashboard and mail, within the cooldown). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The alerts open or acknowledged.</returns>
    [HttpPost("evaluate", Name = "liquidity-planning.alerts.evaluate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LiquidityAlertDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Evaluate(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new EvaluateAlertsCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.alerts_evaluated", "Alerts evaluated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Takes charge of an alert. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The identifier of the alert.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The alert.</returns>
    [HttpPost("{id:guid}/acknowledge", Name = "liquidity-planning.alerts.acknowledge")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LiquidityAlertDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Acknowledge(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AcknowledgeAlertCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.alert_acknowledged", "Alert acknowledged", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Resolves an alert. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The identifier of the alert.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The alert.</returns>
    [HttpPost("{id:guid}/resolve", Name = "liquidity-planning.alerts.resolve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LiquidityAlertDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Resolve(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ResolveAlertCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.alert_resolved", "Alert resolved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

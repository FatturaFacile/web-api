// <copyright file="LiquiditySettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.LiquidityPlanning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.LiquidityPlanning.Settings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The liquidity planning settings: jurisdiction, share capital, thresholds and alert notifications, module "liquidity_planning".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/liquidity-planning/settings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LiquiditySettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module the liquidity planning endpoints belong to.</summary>
    public const string Module = "liquidity_planning";

    /// <summary>Gets the settings of the tenant, the defaults of its country when nothing was saved.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet(Name = "liquidity-planning.settings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LiquiditySettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.settings", "Liquidity planning settings", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves the settings of the tenant. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved settings.</returns>
    [HttpPut(Name = "liquidity-planning.settings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LiquiditySettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<UpdateSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LiquidityPlanningPayload.SettingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.settings_saved", "Settings saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

// <copyright file="LiquidityScenariosController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.LiquidityPlanning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.LiquidityPlanning.Scenarios;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The what-if scenarios: the built-in presets and the scenarios saved by the users, module "liquidity_planning".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/liquidity-planning/scenarios")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LiquidityScenariosController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = LiquiditySettingsController.Module;

    /// <summary>Lists the built-in what-if presets.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presets.</returns>
    [HttpGet("presets", Name = "liquidity-planning.scenarios.presets")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ScenarioPresetDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Presets(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListScenarioPresetsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.presets", "Scenario presets", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the saved what-if scenarios by name.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The scenarios.</returns>
    [HttpGet(Name = "liquidity-planning.scenarios.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WhatIfScenarioDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListScenariosQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.scenarios", "Saved what-if scenarios", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves a what-if scenario. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved scenario.</returns>
    [HttpPost(Name = "liquidity-planning.scenarios.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WhatIfScenarioDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateScenarioCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LiquidityPlanningPayload.ScenarioAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.scenario_saved", "Scenario saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Replaces a what-if scenario.</summary>
    /// <param name="id">The scenario.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved scenario.</returns>
    [HttpPut("{id:guid}", Name = "liquidity-planning.scenarios.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WhatIfScenarioDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateScenarioCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LiquidityPlanningPayload.ScenarioChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.scenario_saved", "Scenario saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a what-if scenario (soft delete).</summary>
    /// <param name="id">The scenario.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("{id:guid}", Name = "liquidity-planning.scenarios.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteScenarioCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}

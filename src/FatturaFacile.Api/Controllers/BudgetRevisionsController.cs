// <copyright file="BudgetRevisionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Budgeting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Budgeting.Revisions;
using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The versions built from another one: forecasts, revisions, scenarios and roll forwards, module "budgeting".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/budgeting/versions/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BudgetRevisionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "budgeting";

    /// <summary>Creates a rolling forecast of an approved version with the actuals of the closed periods.</summary>
    /// <param name="id">The base version.</param>
    /// <param name="body">The reforecast.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("reforecast", Name = "budgeting.versions.reforecast")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetVersionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reforecast(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReforecastBudgetVersionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BudgetPlanningPayload.ReforecastAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "budgetingApi.message.forecast_created", "Forecast created", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a draft revision of an approved budget.</summary>
    /// <param name="id">The approved budget.</param>
    /// <param name="body">The revision.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("revise", Name = "budgeting.versions.revise")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetVersionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Revise(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReviseBudgetVersionCommand> validator, CancellationToken cancellationToken)
    {
        var suffix = await messages.TranslateAsync("budgetingApi.revision_suffix", "Revision :number", cancellationToken).ConfigureAwait(false);
        var command = await BudgetPlanningPayload.ReviseAsync(id, suffix, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "budgetingApi.message.version_revised", "Revised budget created", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a draft scenario with every amount scaled.</summary>
    /// <param name="id">The base version.</param>
    /// <param name="body">The scenario.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("scenario", Name = "budgeting.versions.scenario")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetVersionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Scenario(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateBudgetScenarioCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BudgetPlanningPayload.ScenarioAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "budgetingApi.message.scenario_created", "Scenario created", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Rolls an approved rolling forecast forward to a later window.</summary>
    /// <param name="id">The rolling forecast.</param>
    /// <param name="body">The optional options.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("roll-forward", Name = "budgeting.versions.roll-forward")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetVersionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RollForward(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RollForwardBudgetVersionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BudgetPlanningPayload.RollForwardAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "budgetingApi.message.rolled_forward", "Rolling forecast created", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> CreatedAsync(BudgetVersionDto result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}

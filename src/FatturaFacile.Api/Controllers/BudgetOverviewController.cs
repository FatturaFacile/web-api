// <copyright file="BudgetOverviewController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Budgeting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Budgeting.Dashboard;
using FatturaFacile.Application.Budgeting.Settings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The overview and the control settings of the budgets, module "budgeting".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/budgeting")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BudgetOverviewController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "budgeting";

    /// <summary>Versions per status and budget against actual of one version: version_id, through_period.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dashboard", Name = "budgeting.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BudgetDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var parameters = Request.Query;
        var query = new GetBudgetDashboardQuery(parameters["version_id"], parameters["through_period"]);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("budgetingApi.message.dashboard", "Budget overview", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the thresholds and the override validity.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("spend-control/settings", Name = "budgeting.spend-control.settings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BudgetSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ShowSettings(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBudgetSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("budgetingApi.message.settings", "Budget control settings", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the thresholds and the override validity.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("spend-control/settings", Name = "budgeting.spend-control.settings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateSettings([FromBody] JsonElement body, [FromServices] IValidator<UpdateBudgetSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BudgetControlPayload.SettingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("budgetingApi.message.settings_saved", "Budget control settings saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

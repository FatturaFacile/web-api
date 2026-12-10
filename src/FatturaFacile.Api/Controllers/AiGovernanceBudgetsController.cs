// <copyright file="AiGovernanceBudgetsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AiGovernance;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AiGovernance.Budgets;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The token budgets (company, department, user, feature) and the FinOps summary of the AI consumption (module "ai_governance":
/// read for GET, write otherwise).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ai-governance")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AiGovernanceBudgetsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the budgets with the consumption of a billing period.</summary>
    /// <param name="period">The billing period, "YYYY-MM"; the current month when it is missing or malformed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The budgets, the oldest first.</returns>
    [HttpGet("budgets", Name = "ai-governance.budgets.index")]
    [ModuleAccess(AiGovernanceModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BudgetDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery] string? period, CancellationToken cancellationToken)
    {
        var budgets = await mediator.Send(new ListBudgetsQuery(period), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(budgets, message));
    }

    /// <summary>Creates a monthly token and cost budget. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The budget.</returns>
    [HttpPost("budgets", Name = "ai-governance.budgets.store")]
    [ModuleAccess(AiGovernanceModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateBudgetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiGovernancePayload.CreateBudgetAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var budget = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.budget_saved", "The budget was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(budget, message));
    }

    /// <summary>Changes a budget; only the fields that are sent change. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The budget.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved budget.</returns>
    [HttpPut("budgets/{id:guid}", Name = "ai-governance.budgets.update")]
    [ModuleAccess(AiGovernanceModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateBudgetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiGovernancePayload.UpdateBudgetAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var budget = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.budget_saved", "The budget was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(budget, message));
    }

    /// <summary>Removes a budget.</summary>
    /// <param name="id">The budget.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("budgets/{id:guid}", Name = "ai-governance.budgets.destroy")]
    [ModuleAccess(AiGovernanceModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteBudgetCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.budget_deleted", "The budget was removed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Reads the FinOps summary of a billing period: consumption and cost by feature, department, user and model, the personal
    /// data redacted, the sovereign traffic, the reviews waiting and every budget with its state.
    /// </summary>
    /// <param name="period">The billing period, "YYYY-MM"; the current month when it is missing or malformed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    [HttpGet("finops/summary", Name = "ai-governance.finops.summary")]
    [ModuleAccess(AiGovernanceModule.Name)]
    [ProducesResponseType<ApiResponse<FinOpsSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Summary([FromQuery] string? period, CancellationToken cancellationToken)
    {
        var summary = await mediator.Send(new GetFinOpsSummaryQuery(period), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, message));
    }
}

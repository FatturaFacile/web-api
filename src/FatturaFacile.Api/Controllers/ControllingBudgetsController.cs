// <copyright file="ControllingBudgetsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Controlling;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Controlling.Budgets;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The budget plans: CRUD, seeding, cloning, workflow, grid edits and rolling forecast, module "controlling".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/budgets")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ControllingBudgetsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "controlling";

    /// <summary>Lists the plans, the latest year and version first; "fiscal_year", "plan_type" and "status" narrow the list.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "budgets.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BudgetPlanDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListBudgetPlansQuery(
            GridRequestReader.Read(Request.Query),
            ControllingPayload.Value(Request.Query, "fiscal_year"),
            ControllingPayload.Value(Request.Query, "plan_type"),
            ControllingPayload.Value(Request.Query, "status"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("controllingApi.message.budgets", "Budgets", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates an empty draft plan. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "budgets.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetPlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateBudgetPlanCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ControllingBudgetPayload.PlanAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedPlanAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a budget from the actuals of the previous year. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("seed-from-prior-year", Name = "budgets.seed")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetPlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Seed([FromBody] JsonElement body, [FromServices] IValidator<SeedBudgetPlanCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ControllingBudgetPayload.SeedAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedPlanAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets a plan with its lines.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "budgets.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BudgetPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBudgetPlanQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("controllingApi.message.budget", "Budget", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a draft plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "budgets.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateBudgetPlanCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ControllingBudgetPayload.PlanChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SavedPlanAsync(result, "controllingApi.message.budget_saved", "Budget saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a plan that is not approved or locked (soft delete).</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "budgets.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteBudgetPlanCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Copies a plan with an optional uplift. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/clone", Name = "budgets.clone")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetPlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Clone(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CloneBudgetPlanCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ControllingBudgetPayload.CloneAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedPlanAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Submits a draft plan for approval.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/submit", Name = "budgets.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TransitionBudgetPlanCommand(id, BudgetContract.Submitted), cancellationToken).ConfigureAwait(false);
        return await SavedPlanAsync(result, "controllingApi.message.budget_submitted", "Budget submitted", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Approves a submitted plan; reserved to the approvers.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/approve", Name = "budgets.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TransitionBudgetPlanCommand(id, BudgetContract.Approved), cancellationToken).ConfigureAwait(false);
        return await SavedPlanAsync(result, "controllingApi.message.budget_approved", "Budget approved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Locks an approved plan; reserved to the approvers.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/lock", Name = "budgets.lock")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Lock(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TransitionBudgetPlanCommand(id, BudgetContract.Locked), cancellationToken).ConfigureAwait(false);
        return await SavedPlanAsync(result, "controllingApi.message.budget_locked", "Budget locked", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates and changes lines of a draft plan in one batch. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body: "lines".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}/lines/bulk", Name = "budgets.lines.bulk")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BulkLines(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<BulkBudgetLinesCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ControllingBudgetPayload.LinesAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SavedPlanAsync(result, "controllingApi.message.budget_lines_saved", "Budget lines saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates the rolling forecast of a plan. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/generate-rolling-forecast", Name = "budgets.rolling-forecast")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetPlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RollingForecast(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<GenerateRollingForecastCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ControllingBudgetPayload.ForecastAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedPlanAsync(result, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> CreatedPlanAsync(BudgetPlanDto plan, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("controllingApi.message.budget_saved", "Budget saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(plan, message));
    }

    private async Task<IActionResult> SavedPlanAsync(BudgetPlanDto plan, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(plan, message));
    }
}

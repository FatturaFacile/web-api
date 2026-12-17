// <copyright file="BudgetSpendControlController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Budgeting;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Budgeting.Audit;
using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The spend lock: availability, checks, commitments, rules and override requests.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/budgeting/spend-control")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BudgetSpendControlController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "budgeting";

    /// <summary>Available budget of a scope.</summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The availability.</returns>
    [HttpGet("availability", Name = "budgeting.spend-control.availability")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BudgetAvailabilityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Availability(CancellationToken cancellationToken)
    {
        var p = Request.Query;
        var query = new GetBudgetAvailabilityQuery(p["date"], p["account_id"], p["cost_center_id"], p["project_id"]);
        return await OkAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), "availability", "Available budget", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Would a spend pass the spend lock.</summary>
    /// <param name="body">The spend.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The decision.</returns>
    [HttpPost("check", Name = "budgeting.spend-control.check")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetSpendDecisionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Check([FromBody] JsonElement body, [FromServices] IValidator<CheckBudgetSpendQuery> validator, CancellationToken cancellationToken)
    {
        var query = await BudgetSpendPayload.CheckAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await OkAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), "decision", "Spend checked", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the commitments.</summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The commitments.</returns>
    [HttpGet("commitments", Name = "budgeting.spend-control.commitments")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BudgetCommitmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Commitments(CancellationToken cancellationToken)
    {
        var p = Request.Query;
        var query = new ListBudgetCommitmentsQuery(GridRequestReader.Read(p), p["status"], p["source_type"], p["fiscal_year"], p["cost_center_id"], p["project_id"]);
        return await PageAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), "commitments", "Budget commitments", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the controls that did not pass cleanly.</summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The controls.</returns>
    [HttpGet("checks", Name = "budgeting.spend-control.checks")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BudgetSpendCheckDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Checks(CancellationToken cancellationToken)
    {
        var p = Request.Query;
        var query = new ListBudgetSpendChecksQuery(GridRequestReader.Read(p), p["outcome"], p["source_type"], p["source_id"], p["cost_center_id"]);
        return await PageAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), "checks", "Spend controls", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the spend rules.</summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The rules.</returns>
    [HttpGet("rules", Name = "budgeting.spend-control.rules.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BudgetSpendRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Rules(CancellationToken cancellationToken)
    {
        var query = new ListBudgetSpendRulesQuery(GridRequestReader.Read(Request.Query));
        return await PageAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), "rules", "Spend rules", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a spend rule.</summary>
    /// <param name="body">The rule.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The response.</returns>
    [HttpPost("rules", Name = "budgeting.spend-control.rules.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetSpendRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreRule([FromBody] JsonElement body, [FromServices] IValidator<CreateBudgetSpendRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BudgetSpendPayload.CreateRuleAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "rule_saved", "Spend rule saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a spend rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The changes.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The response.</returns>
    [HttpPut("rules/{id:guid}", Name = "budgeting.spend-control.rules.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetSpendRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateRule(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateBudgetSpendRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BudgetSpendPayload.UpdateRuleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await OkAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "rule_saved", "Spend rule saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a spend rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>No content.</returns>
    [HttpDelete("rules/{id:guid}", Name = "budgeting.spend-control.rules.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyRule(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteBudgetSpendRuleCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the override requests.</summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The overrides.</returns>
    [HttpGet("overrides", Name = "budgeting.spend-control.overrides.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BudgetOverrideDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Overrides(CancellationToken cancellationToken)
    {
        var p = Request.Query;
        var query = new ListBudgetOverridesQuery(GridRequestReader.Read(p), p["status"], p["scope"], p["source_id"]);
        return await PageAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), "overrides", "Override requests", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Requests an override.</summary>
    /// <param name="body">The request.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The response.</returns>
    [HttpPost("overrides", Name = "budgeting.spend-control.overrides.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetOverrideDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreOverride([FromBody] JsonElement body, [FromServices] IValidator<RequestBudgetOverrideCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BudgetSpendPayload.OverrideAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "override_requested", "Override requested", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows an override.</summary>
    /// <param name="id">The override.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The response.</returns>
    [HttpGet("overrides/{id:guid}", Name = "budgeting.spend-control.overrides.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BudgetOverrideDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowOverride(Guid id, CancellationToken cancellationToken) =>
        await OkAsync(await mediator.Send(new GetBudgetOverrideQuery(id), cancellationToken).ConfigureAwait(false), "override", "Override request", cancellationToken).ConfigureAwait(false);

    /// <summary>Approves an override.</summary>
    /// <param name="id">The override.</param>
    /// <param name="body">The amount, expiry and comment.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The response.</returns>
    [HttpPost("overrides/{id:guid}/approve", Name = "budgeting.spend-control.overrides.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetOverrideDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Approve(Guid id, [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<DecideBudgetOverrideCommand> validator, CancellationToken cancellationToken) =>
        DecideAsync(id, DecideBudgetOverrideCommandHandler.Approve, body, validator, cancellationToken);

    /// <summary>Rejects an override.</summary>
    /// <param name="id">The override.</param>
    /// <param name="body">The comment.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The response.</returns>
    [HttpPost("overrides/{id:guid}/reject", Name = "budgeting.spend-control.overrides.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetOverrideDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Reject(Guid id, [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<DecideBudgetOverrideCommand> validator, CancellationToken cancellationToken) =>
        DecideAsync(id, DecideBudgetOverrideCommandHandler.Reject, body, validator, cancellationToken);

    /// <summary>Withdraws an override.</summary>
    /// <param name="id">The override.</param>
    /// <param name="body">The comment.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The response.</returns>
    [HttpPost("overrides/{id:guid}/cancel", Name = "budgeting.spend-control.overrides.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetOverrideDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Cancel(Guid id, [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<DecideBudgetOverrideCommand> validator, CancellationToken cancellationToken) =>
        DecideAsync(id, DecideBudgetOverrideCommandHandler.Cancel, body, validator, cancellationToken);

    /// <summary>The audit trail of an override.</summary>
    /// <param name="id">The override.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The events.</returns>
    [HttpGet("overrides/{id:guid}/history", Name = "budgeting.spend-control.overrides.history")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BudgetAuditEventDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> History(Guid id, CancellationToken cancellationToken)
    {
        var query = new ListBudgetOverrideHistoryQuery(id, GridRequestReader.Read(Request.Query));
        return await PageAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), "override_history", "Override history", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> DecideAsync(Guid id, string action, JsonElement? body, IValidator<DecideBudgetOverrideCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BudgetSpendPayload.DecisionAsync(id, action, body, validator, cancellationToken).ConfigureAwait(false);
        return await OkAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "override_" + action, "Override " + action, cancellationToken).ConfigureAwait(false);
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("budgetingApi.message." + key, fallback, cancellationToken);

    private async Task<IActionResult> OkAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(data, await MessageAsync(key, fallback, cancellationToken).ConfigureAwait(false)));

    private async Task<IActionResult> CreatedAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, ApiResponse.Created(data, await MessageAsync(key, fallback, cancellationToken).ConfigureAwait(false)));

    private async Task<IActionResult> PageAsync<T>(GridResult<T> result, string key, string fallback, CancellationToken cancellationToken) =>
        result.IsValues
            ? Ok(ApiResponse.Values(result.Values!))
            : Ok(ApiResponse.Paged(result.Page!, await MessageAsync(key, fallback, cancellationToken).ConfigureAwait(false)));
}

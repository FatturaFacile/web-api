// <copyright file="HumanResourcesGoalsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.HumanResources;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.Goals;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Goals and OKR: goal cycles, cascading goals of the company, of the teams and of the employees, their key results and check-ins,
/// and the weighted goal progress of an employee. Reading needs access to the human resources module; changing needs write access.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr")]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class HumanResourcesGoalsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";
    private const int PerPage = 100;

    /// <summary>Lists the goal cycles of the company, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("goal-cycles", Name = "hr.goal-cycles.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GoalCycleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Cycles(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListGoalCyclesQuery(GridRequestReader.Read(Request.Query, PerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.goal_cycles", "Goal cycles", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a goal cycle in draft or active. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("goal-cycles", Name = "hr.goal-cycles.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoalCycleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreCycle([FromBody] JsonElement body, [FromServices] IValidator<CreateGoalCycleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrGoalPayload.CycleAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.goal_cycle_saved", "Goal cycle saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes the name, the dates or the status (draft or active) of a cycle that is not closed.</summary>
    /// <param name="id">The goal cycle.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("goal-cycles/{id:guid}", Name = "hr.goal-cycles.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoalCycleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateCycle(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateGoalCycleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrGoalPayload.CycleChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.goal_cycle_saved", "Goal cycle saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Closes a cycle: its goals are frozen, finished goals are marked completed and drafts are cancelled.</summary>
    /// <param name="id">The goal cycle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("goal-cycles/{id:guid}/close", Name = "hr.goal-cycles.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoalCycleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CloseCycle(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CloseGoalCycleCommand(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.goal_cycle_closed", "Goal cycle closed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the goals with their key results, by level and title. Query: "goal_cycle_id", "level", "employee_id", "team_id",
    /// "parent_goal_id" and "status".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("goals", Name = "hr.goals.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GoalDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Goals(CancellationToken cancellationToken)
    {
        var query = new ListGoalsQuery(
            GridRequestReader.Read(Request.Query, PerPage),
            QueryGuid("goal_cycle_id"),
            QueryText("level"),
            QueryGuid("employee_id"),
            QueryGuid("team_id"),
            QueryGuid("parent_goal_id"),
            QueryText("status"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.goals", "Goals", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a goal of the company, of a team or of an employee, optionally cascading from a parent goal of a higher level and with
    /// its key results. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("goals", Name = "hr.goals.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoalDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreGoal([FromBody] JsonElement body, [FromServices] IValidator<CreateGoalCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrGoalPayload.GoalAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.goal_saved", "Goal saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads a goal with its key results, check-ins, parent and child goals.</summary>
    /// <param name="id">The goal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("goals/{id:guid}", Name = "hr.goals.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<GoalDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowGoal(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGoalQuery(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.goal", "Goal", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the title, description, weight, due date, status or parent of a goal of a cycle that is not closed. The cycle, level,
    /// employee, team and key results of a goal cannot be changed here.
    /// </summary>
    /// <param name="id">The goal.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("goals/{id:guid}", Name = "hr.goals.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateGoal(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateGoalCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrGoalPayload.GoalChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.goal_saved", "Goal saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a goal and its key results; its child goals become top goals.</summary>
    /// <param name="id">The goal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("goals/{id:guid}", Name = "hr.goals.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DestroyGoal(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteGoalCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Adds a measurable key result to a goal; the goal progress is recomputed. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The goal.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("goals/{id:guid}/key-results", Name = "hr.goals.key-results.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoalKeyResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreKeyResult(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddGoalKeyResultCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrGoalPayload.KeyResultAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.goal_key_result_saved", "Key result saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the check-ins of a goal, newest first.</summary>
    /// <param name="id">The goal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("goals/{id:guid}/check-ins", Name = "hr.goals.check-ins.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GoalCheckInDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CheckIns(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListGoalCheckInsQuery(GridRequestReader.Read(Request.Query, PerPage), id), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.goal_check_ins", "Goal check-ins", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Records the new value of a key result ("key_result_id" and "value"), or the progress of a goal that has no key results or child
    /// goals ("progress", 0 to 100). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The goal.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("goals/{id:guid}/check-ins", Name = "hr.goals.check-ins.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoalCheckInDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreCheckIn(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CheckInGoalCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrGoalPayload.CheckInAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.goal_check_in_saved", "Check-in saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a key result; the goal progress is recomputed.</summary>
    /// <param name="id">The key result.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("goal-key-results/{id:guid}", Name = "hr.goal-key-results.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoalKeyResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateKeyResult(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateGoalKeyResultCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrGoalPayload.KeyResultChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.goal_key_result_saved", "Key result saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a key result; the goal progress is recomputed.</summary>
    /// <param name="id">The key result.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("goal-key-results/{id:guid}", Name = "hr.goal-key-results.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DestroyKeyResult(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteGoalKeyResultCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>
    /// Reads the weighted average progress (0-100) of the active and completed goals of an employee, optionally of one cycle
    /// ("goal_cycle_id"): the figure a performance review can use as its goals score. It is null without goals.
    /// </summary>
    /// <param name="id">The employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("employees/{id:guid}/goal-progress", Name = "hr.employees.goal-progress")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<GoalProgressDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> EmployeeProgress(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEmployeeGoalProgressQuery(id, QueryGuid("goal_cycle_id")), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.employee_goal_progress", "Employee goal progress", cancellationToken).ConfigureAwait(false);
    }

    private static RequestValidationException Invalid(string field, string message) =>
        new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [field] = [message] });

    private string? QueryText(string key)
    {
        var raw = Request.Query[key].ToString().Trim();
        return raw.Length == 0 ? null : raw;
    }

    private Guid? QueryGuid(string key)
    {
        var raw = Request.Query[key].ToString();
        var parsed = Guid.TryParseExact(raw, "D", out var id) ? id : (Guid?)null;
        return raw.Length == 0 || parsed is not null ? parsed : throw Invalid(key, $"The {key.Replace('_', ' ')} field must be a valid UUID.");
    }

    private async Task<IActionResult> ListedAsync<T>(GridResult<T> result, string key, string fallback, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> SucceededAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> CreatedAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}

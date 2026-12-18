// <copyright file="HumanResourcesTimeRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.HumanResources;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Overtime rules and the overtime of an employee, the night work compensation, the monthly closings of the working time with
/// the transfer to the payroll inputs, time badges and schedule groups. The overtime and the night work balance of a user
/// follow the working time access (everyone the own, owners and administrators anybody's); the other routes need access to the
/// human resources module.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr")]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class HumanResourcesTimeRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";
    private const int ConfigurationPerPage = 200;
    private const int ClosingsPerPage = 24;
    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>Works out the overtime of an employee by day, ISO week and rule.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("time/overtime", Name = "hr.time.overtime")]
    [ProducesResponseType<ApiResponse<OvertimeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Overtime(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOvertimeQuery(QueryGuid("user_id"), QueryDate("from"), QueryDate("to")), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_overtime", "Overtime", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the night work compensation banks of a calendar year (ArG Art. 17b). With "user_id" the balance of that employee is
    /// first evaluated again from the recorded working time, so the call writes the balance row.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("time/night-work-balances", Name = "hr.time.night-work-balances")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NightWorkBalanceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> NightWorkBalances(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListNightWorkBalancesQuery(QueryInt("year"), QueryGuid("user_id")), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.night_work_balances", "Night work balances", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the overtime rules by basis and threshold.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("overtime-rules", Name = "hr.overtime-rules.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OvertimeRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Rules(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOvertimeRulesQuery(GridRequestReader.Read(Request.Query, ConfigurationPerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.overtime_rules", "Overtime rules", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates an overtime rule. Rules of the same basis form tiers by threshold.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("overtime-rules", Name = "hr.overtime-rules.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OvertimeRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreRule([FromBody] JsonElement body, [FromServices] IValidator<CreateOvertimeRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeRulesPayload.RuleAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.overtime_rule_saved", "Overtime rule saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes an overtime rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("overtime-rules/{id:guid}", Name = "hr.overtime-rules.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OvertimeRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateRule(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateOvertimeRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeRulesPayload.RuleChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.overtime_rule_saved", "Overtime rule saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes an overtime rule (soft delete).</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("overtime-rules/{id:guid}", Name = "hr.overtime-rules.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyRule(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteOvertimeRuleCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the monthly closings of the working time, latest month first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("time-closings", Name = "hr.time-closings.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TimeClosingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Closings(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTimeClosingsQuery(GridRequestReader.Read(Request.Query, ClosingsPerPage), QueryInt("year")), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.time_closings", "Time closings", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Closes the working time records of a month: clock events, daily records and time entries of the month can no longer be
    /// created, corrected or deleted until the month is reopened.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("time-closings", Name = "hr.time-closings.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TimeClosingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close([FromBody] JsonElement body, [FromServices] IValidator<CloseTimePeriodCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeRulesPayload.ClosingAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.time_closed", "Month closed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reopens a closed month; the reason stays in the history of the working time.</summary>
    /// <param name="id">The closing.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("time-closings/{id:guid}/reopen", Name = "hr.time-closings.reopen")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TimeClosingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reopen(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReopenTimeClosingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeRulesPayload.ReopenAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_reopened", "Month reopened", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Works out the variable payroll inputs of a month from the working time of every employee linked to a user: the hours of
    /// hourly paid employees (1001), the overtime at 125 percent (1010), the 25 percent night supplement of occasional night
    /// workers (1020) and the 50 percent Sunday and public holiday supplement (1030). Regular night workers get compensatory
    /// rest instead of the cash supplement. Running it again overwrites the inputs of the same employee, month and wage type,
    /// so it answers 200; the month does not have to be closed first.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("time-closings/{year:int}/{month:int}/transfer-to-payroll", Name = "hr.time-closings.transfer-to-payroll")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayrollTransferDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TransferToPayroll(int year, int month, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TransferTimeToPayrollCommand(year, month), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_transferred", "Working time transferred to payroll", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Links a badge code to a user, so the punches of a reader are recorded for them.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("time-badges", Name = "hr.time-badges.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TimeBadgeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreBadge([FromBody] JsonElement body, [FromServices] IValidator<CreateTimeBadgeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeRulesPayload.BadgeAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.time_badge_saved", "Badge saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the schedule groups by name, with the versions of their rules.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("schedule-groups", Name = "hr.schedule-groups.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ScheduleGroupDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Groups(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListScheduleGroupsQuery(GridRequestReader.Read(Request.Query, ConfigurationPerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.schedule_groups", "Schedule groups", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a schedule group.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("schedule-groups", Name = "hr.schedule-groups.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScheduleGroupDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreGroup([FromBody] JsonElement body, [FromServices] IValidator<CreateScheduleGroupCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeRulesPayload.GroupAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.schedule_group_saved", "Schedule group saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Adds a version of the rules of a schedule group, in force from a day. Versions are never edited.</summary>
    /// <param name="id">The group.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("schedule-groups/{id:guid}/rules", Name = "hr.schedule-groups.rules.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScheduleGroupRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreGroupRule(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddScheduleGroupRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeRulesPayload.GroupRuleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.schedule_rule_saved", "Schedule rule saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Puts a user in a schedule group over a period.</summary>
    /// <param name="id">The group.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("schedule-groups/{id:guid}/members", Name = "hr.schedule-groups.members.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScheduleGroupMemberDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreGroupMember(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddScheduleGroupMemberCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeRulesPayload.MemberAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.schedule_member_saved", "Schedule group member saved", cancellationToken).ConfigureAwait(false);
    }

    private static RequestValidationException Invalid(string field, string message) =>
        new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [field] = [message] });

    private static Guid? ParseGuid(string raw) => Guid.TryParseExact(raw, "D", out var parsed) ? parsed : null;

    private static int? ParseInt(string raw) => int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;

    private static DateOnly? ParseDate(string raw) =>
        DateOnly.TryParseExact(raw, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed : null;

    private Guid? QueryGuid(string key) => Read(key, ParseGuid, $"The {key.Replace('_', ' ')} field must be a valid UUID.");

    private int? QueryInt(string key) => Read(key, ParseInt, $"The {key} field must be an integer.");

    private DateOnly? QueryDate(string key) => Read(key, ParseDate, $"The {key} field must match the format Y-m-d.");

    private T? Read<T>(string key, Func<string, T?> parse, string message)
        where T : struct
    {
        var raw = Request.Query[key].ToString();
        var parsed = parse(raw);
        return raw.Length == 0 || parsed is not null ? parsed : throw Invalid(key, message);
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

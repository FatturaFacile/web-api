// <copyright file="AttendanceTimesheetsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Attendance;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Attendance;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The monthly and daily timesheets, the acknowledgement of a day with findings, the monthly close for payroll and the time bank. The
/// employees reach their own figures with the module "attendance_self", the personnel office the validation, the close and the manual
/// postings with the module "attendance".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/attendance")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AttendanceTimesheetsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string SelfModule = "attendance_self";
    private const string OfficeModule = "attendance";
    private const string Me = "me";

    /// <summary>Reads the monthly timesheet of the caller, or of an employee for the personnel office.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("timesheets/monthly", Name = "attendance.timesheets.monthly")]
    [ModuleAccess(SelfModule)]
    [ProducesResponseType<ApiResponse<AttMonthlyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Monthly(CancellationToken cancellationToken)
    {
        var query = new GetMonthlyTimesheetQuery(
            AttendanceQuery.Uuid(Request.Query, "employee_id"),
            AttendanceQuery.Number(Request.Query, "year"),
            AttendanceQuery.Number(Request.Query, "month"),
            AttendanceQuery.Text(Request.Query, "jurisdiction"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "att.message.timesheet_monthly", "Monthly timesheet", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the breakdown of one working day: its summary, punches, correction requests and history.</summary>
    /// <param name="workDate">The local day, as yyyy-MM-dd.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("timesheets/daily/{workDate}", Name = "attendance.timesheets.daily")]
    [ModuleAccess(SelfModule)]
    [ProducesResponseType<ApiResponse<AttDailyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Daily(string workDate, CancellationToken cancellationToken)
    {
        var query = new GetDailyTimesheetQuery(AttendanceQuery.ParseDay(workDate, "work_date"), AttendanceQuery.Uuid(Request.Query, "employee_id"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "att.message.timesheet_daily", "Daily timesheet", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Approves the overtime of a month, splits it between the time bank and the payroll and locks the month for payroll. An employee that
    /// cannot be closed is reported with the reason and never stops the others. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("timesheets/monthly-close", Name = "attendance.timesheets.monthly-close")]
    [ModuleAccess(OfficeModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttMonthlyCloseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MonthlyClose([FromBody] JsonElement body, [FromServices] IValidator<CloseMonthCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AttendanceTimesheetPayload.CloseAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return result.Blocked.Count == 0
            ? await OkAsync(result, "att.message.month_closed", "Month closed", cancellationToken).ConfigureAwait(false)
            : await OkAsync(result, "att.message.month_closed_partially", "Month closed for some employees only", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Acknowledges a day with findings so the month can be closed. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The timesheet.</param>
    /// <param name="body">The optional request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("timesheets/{id:guid}/validate", Name = "attendance.timesheets.validate")]
    [ModuleAccess(OfficeModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttTimesheetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Validate(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ValidateTimesheetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AttendanceTimesheetPayload.ValidationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "att.message.timesheet_validated", "Timesheet validated", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the time bank: both balances, the latest postings, the meal vouchers of the month and the telework quota. "me" is the caller.</summary>
    /// <param name="employeeId">The employee, or "me".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("time-bank/{employeeId}", Name = "attendance.time-bank")]
    [ModuleAccess(SelfModule)]
    [ProducesResponseType<ApiResponse<AttTimeBankStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TimeBank(string employeeId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTimeBankQuery(Person(employeeId)), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "att.message.time_bank", "Time bank", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the immutable postings of the time bank of an employee, newest first. "me" is the caller.</summary>
    /// <param name="employeeId">The employee, or "me".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("time-bank/{employeeId}/ledger", Name = "attendance.time-bank.ledger")]
    [ModuleAccess(SelfModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AttTimeBankTransactionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ledger(string employeeId, CancellationToken cancellationToken)
    {
        var query = new ListTimeBankLedgerQuery(
            GridRequestReader.Read(Request.Query),
            Person(employeeId),
            AttendanceQuery.Text(Request.Query, "bucket"),
            AttendanceQuery.Text(Request.Query, "type"),
            AttendanceQuery.Day(Request.Query, "from"),
            AttendanceQuery.Day(Request.Query, "to"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "att.message.time_bank_ledger", "Time bank postings", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records a manual posting of the time bank with its reason. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("time-bank/{employeeId}/adjustments", Name = "attendance.time-bank.adjustments")]
    [ModuleAccess(OfficeModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttAdjustmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Adjust(string employeeId, [FromBody] JsonElement body, [FromServices] IValidator<AdjustTimeBankCommand> validator, CancellationToken cancellationToken)
    {
        var person = AttendanceQuery.ParseGuid(employeeId, "employee_id");
        var command = await AttendanceTimesheetPayload.AdjustmentAsync(person, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("att.message.time_bank_adjusted", "Time bank adjusted", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    private static Guid? Person(string employeeId) =>
        string.Equals(employeeId, Me, StringComparison.OrdinalIgnoreCase) ? null : AttendanceQuery.ParseGuid(employeeId, "employee_id");

    private async Task<IActionResult> OkAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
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
}

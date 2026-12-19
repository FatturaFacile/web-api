// <copyright file="LeaveManagementCalendarsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.LeaveManagement;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.LeaveManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The department absence calendar, the comporto and curtailment evaluation, the holiday calendars and the holiday catalog.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/leave-management")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LeaveManagementCalendarsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "leave_management";

    /// <summary>Evaluates the Italian comporto and the Swiss vacation curtailment of an employee.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("comporto-curtailment", Name = "leave-management.comporto-curtailment")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LmComportoEvaluationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Comporto(CancellationToken cancellationToken)
    {
        var query = new EvaluateComportoQuery(
            Raw(Request.Query, "employee_id"),
            FiscalYear(Raw(Request.Query, "fiscal_year")),
            Raw(Request.Query, "country"),
            QueryFlags.Parse(Raw(Request.Query, "apply_curtailment")) ?? false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lm.message.comporto_curtailment", "Comporto and curtailment evaluation", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows the absence calendar of a department with holidays and the minimum staffing day by day.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("department-calendar", Name = "leave-management.department-calendar")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LmGanttDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DepartmentCalendar(CancellationToken cancellationToken)
    {
        var query = new GetDepartmentCalendarQuery(
            Raw(Request.Query, "from"),
            Raw(Request.Query, "to"),
            QueryGuids.Read(Raw(Request.Query, "department_id")),
            Raw(Request.Query, "country"),
            Raw(Request.Query, "canton_or_province_code"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lm.message.department_calendar", "Department absence calendar", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the holiday calendars, latest year first (country, year and canton_or_province_code narrow the list).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("holiday-calendars", Name = "leave-management.holiday-calendars.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LmHolidayCalendarDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> HolidayCalendars(CancellationToken cancellationToken)
    {
        var year = Raw(Request.Query, "year");
        int? parsedYear = int.TryParse(year, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : null;
        var query = new ListHolidayCalendarsQuery(
            GridRequestReader.Read(Request.Query),
            Raw(Request.Query, "country"),
            parsedYear,
            Raw(Request.Query, "canton_or_province_code"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("lm.message.holiday_calendars", "Holiday calendars", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Generates the statutory holidays of a country and year: the Swiss federal and cantonal days or the Italian national days and patron saint.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("holidays/catalog", Name = "leave-management.holidays.catalog")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LmHolidayCatalogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> HolidayCatalog(CancellationToken cancellationToken)
    {
        var year = Raw(Request.Query, "year");
        var query = new GetHolidayCatalogQuery(
            Raw(Request.Query, "country"),
            FiscalYear(year),
            Raw(Request.Query, "canton_or_province_code"),
            Raw(Request.Query, "municipality_name"),
            Raw(Request.Query, "municipality_patron_saint_date"),
            Raw(Request.Query, "municipality_patron_saint_name"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lm.message.holiday_catalog", "Holiday catalog", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a holiday calendar; without holidays it gets the statutory holidays of its jurisdiction.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("holiday-calendars", Name = "leave-management.holiday-calendars.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LmHolidayCalendarDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreHolidayCalendar([FromBody] JsonElement body, [FromServices] IValidator<SaveHolidayCalendarCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LeaveManagementPayload.HolidayCalendarAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lm.message.calendar_created", "Holiday calendar created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Replaces a holiday calendar.</summary>
    /// <param name="id">The calendar.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("holiday-calendars/{id:guid}", Name = "leave-management.holiday-calendars.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LmHolidayCalendarDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateHolidayCalendar(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveHolidayCalendarCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LeaveManagementPayload.HolidayCalendarAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lm.message.calendar_updated", "Holiday calendar updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a holiday calendar.</summary>
    /// <param name="id">The calendar.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("holiday-calendars/{id:guid}", Name = "leave-management.holiday-calendars.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyHolidayCalendar(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteHolidayCalendarCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Reads a query value as text.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="key">The name.</param>
    /// <returns>The text, empty when missing.</returns>
    private static string Raw(IQueryCollection query, string key) => query[key].ToString();

    /// <summary>Reads the fiscal year; a year that is not a number is 0 (Laravel's integer cast), which the validation refuses.</summary>
    /// <param name="raw">The text.</param>
    /// <returns>The year, null when empty.</returns>
    private static int? FiscalYear(string raw) =>
        raw.Length == 0 ? null : ParseOrZero(raw);

    /// <summary>Parses a whole number, 0 when the text is not one.</summary>
    /// <param name="raw">The text.</param>
    /// <returns>The number.</returns>
    private static int ParseOrZero(string raw) =>
        int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : 0;
}

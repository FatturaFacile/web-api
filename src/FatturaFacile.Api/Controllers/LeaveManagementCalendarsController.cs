// <copyright file="LeaveManagementCalendarsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.LeaveManagement;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The department absence calendar, the comporto and curtailment evaluation and the holiday calendars.</summary>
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
            Request.Query["employee_id"].ToString(),
            FiscalYear(Request.Query["fiscal_year"].ToString()),
            Request.Query["country"].ToString(),
            QueryFlags.Parse(Request.Query["apply_curtailment"].ToString()) ?? false);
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
            Request.Query["from"].ToString(),
            Request.Query["to"].ToString(),
            QueryGuids.Read(Request.Query["department_id"].ToString()),
            Request.Query["country"].ToString(),
            Request.Query["canton_or_province_code"].ToString());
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
        var year = Request.Query["year"].ToString();
        int? parsedYear = int.TryParse(year, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : null;
        var query = new ListHolidayCalendarsQuery(
            GridRequestReader.Read(Request.Query),
            Request.Query["country"].ToString(),
            parsedYear,
            Request.Query["canton_or_province_code"].ToString());
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("lm.message.holiday_calendars", "Holiday calendars", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    // A year that is not a number is 0 (Laravel's integer cast), which the validation refuses.
    private static int? FiscalYear(string raw)
    {
        if (raw.Length == 0)
        {
            return null;
        }

        return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : 0;
    }
}

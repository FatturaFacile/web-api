// <copyright file="HumanResourcesTimeReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.HumanResources;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.TimeClockDetails;
using FatturaFacile.Application.HumanResources.TimeProfiles;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Working time reports, legal exports, the integrity check of the history, time profiles, presence, payroll view, meal
/// bookings and the import of punches. The employee is the user: everyone reaches the own records, the owners and
/// administrators of the company reach all of them, so these routes need no access to the module.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr/time")]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class HumanResourcesTimeReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int AuditPerPage = 50;

    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>Lists the tamper-evident history of the working time records, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("audit", Name = "hr.time.audit")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TimeAuditEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Audit(CancellationToken cancellationToken)
    {
        var query = new ListTimeAuditQuery(GridRequestReader.Read(Request.Query, AuditPerPage), QueryGuid("employee_id"), QueryDate("from"), QueryDate("to"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.time_audit", "Time audit", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Finds the violations of the legal working time rules of a user in a period (IT D.Lgs. 66/2003, CH OLL 1).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("compliance-alerts", Name = "hr.time.compliance-alerts")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TimeComplianceAlertDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ComplianceAlerts(CancellationToken cancellationToken)
    {
        var query = new GetTimeComplianceAlertsQuery(QueryGuid("employee_id"), QueryDate("from"), QueryDate("to"), QueryText("jurisdiction"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_compliance_alerts", "Compliance alerts", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Downloads the legal working time export of a period: LUL (Italy) or SECO (Switzerland) CSV.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file.</returns>
    [HttpGet("export", Name = "hr.time.export")]
    [Produces("text/csv")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var query = new ExportTimeQuery(QueryGuid("employee_id"), QueryDate("from"), QueryDate("to"), QueryText("format"), QueryText("jurisdiction"));
        var file = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Verifies the SHA-256 hash chain of the working time history of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("verify-integrity", Name = "hr.time.verify-integrity")]
    [ProducesResponseType<ApiResponse<TimeIntegrityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> VerifyIntegrity(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VerifyTimeIntegrityQuery(), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_integrity", "Time history integrity", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Evaluates the working time of a user in a period against the labour law.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("report", Name = "hr.time.report")]
    [ProducesResponseType<ApiResponse<TimeReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Report(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTimeReportQuery(QueryGuid("employee_id"), QueryDate("from"), QueryDate("to")), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_report", "Working time report", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the time profile of a user.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("profiles/{userId:guid}", Name = "hr.time.profiles.show")]
    [ProducesResponseType<ApiResponse<TimeProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowProfile(Guid userId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTimeProfileQuery(userId), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_profile", "Time profile", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Saves the time profile of a user; every change goes to the tamper-evident history.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("profiles/{userId:guid}", Name = "hr.time.profiles.save")]
    [ProducesResponseType<ApiResponse<TimeProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveProfile(Guid userId, [FromBody] JsonElement body, [FromServices] IValidator<SaveTimeProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeReportsPayload.ProfileAsync(userId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_profile_saved", "Time profile saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the working time of a user as the payroll may read it: tolerance, rounding and allowances never change the records.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("payroll-view", Name = "hr.time.payroll-view")]
    [ProducesResponseType<ApiResponse<PayrollTimeViewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PayrollView(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPayrollTimeViewQuery(QueryGuid("employee_id"), QueryDate("from"), QueryDate("to")), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_payroll_view", "Payroll view of working time", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the people who are working or on a break now, from the last clock event of the last two days.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("presence", Name = "hr.time.presence")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TimePresenceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Presence(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTimePresenceQuery(), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_presence", "Presence", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the meal bookings of a user in a period.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("meal-bookings", Name = "hr.time.meal-bookings.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MealBookingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MealBookings(CancellationToken cancellationToken)
    {
        var query = new ListMealBookingsQuery(GridRequestReader.Read(Request.Query), QueryGuid("employee_id"), QueryDate("from"), QueryDate("to"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.meal_bookings", "Meal bookings", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Books a meal for now, once per user, day and kind. A booking for somebody else or in the past is for the owners and
    /// administrators. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("meal-bookings", Name = "hr.time.meal-bookings.store")]
    [ProducesResponseType<ApiResponse<MealBookingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BookMeal([FromBody] JsonElement body, [FromServices] IValidator<BookMealCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeReportsPayload.MealAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.meal_booked", "Meal booked", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>
    /// Imports punches from a reader in a neutral form. A reader id with an external id makes the import repeatable. Send
    /// an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("punches/import", Name = "hr.time.punches.import")]
    [ProducesResponseType<ApiResponse<PunchImportResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ImportPunches([FromBody] JsonElement body, [FromServices] IValidator<ImportTimePunchesCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeReportsPayload.PunchesAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.punches_imported", "Punches imported", cancellationToken).ConfigureAwait(false);
    }

    private static RequestValidationException Invalid(string field, string message) =>
        new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [field] = [message] });

    private static Guid? ParseGuid(string raw) => Guid.TryParseExact(raw, "D", out var parsed) ? parsed : null;

    private static DateOnly? ParseDate(string raw) =>
        DateOnly.TryParseExact(raw, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed : null;

    private string? QueryText(string key)
    {
        var raw = Request.Query[key].ToString().Trim();
        return raw.Length == 0 ? null : raw;
    }

    private Guid? QueryGuid(string key) => Read(key, ParseGuid, $"The {key.Replace('_', ' ')} field must be a valid UUID.");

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
}

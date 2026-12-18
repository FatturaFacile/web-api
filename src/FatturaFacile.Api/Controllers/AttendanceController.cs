// <copyright file="AttendanceController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The time clock: the shift of the signed-in employee, the punches from web and mobile (position and Wi-Fi read at the punch only), the
/// simplified daily entry, the company configuration and the geofence sites. The employees reach the clock with the module
/// "attendance_self", the personnel office the configuration and the sites with the module "attendance".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/attendance")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AttendanceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string SelfModule = "attendance_self";
    private const string OfficeModule = "attendance";

    /// <summary>Reads the shift state, the live minutes and the next actions of the caller, or of an employee for the personnel office.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("status", Name = "attendance.status")]
    [ModuleAccess(SelfModule)]
    [ProducesResponseType<ApiResponse<AttStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Status(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAttendanceStatusQuery(QueryGuid("employee_id")), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "att.message.status", "Attendance status", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the active geofence sites for the client side badge.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("sites", Name = "attendance.sites")]
    [ModuleAccess(SelfModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AttSiteDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Sites(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListActiveSitesQuery(), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "att.message.sites", "Active sites", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the attendance configuration of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settings", Name = "attendance.settings.show")]
    [ModuleAccess(SelfModule)]
    [ProducesResponseType<ApiResponse<AttSettingDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SettingsShow(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAttendanceSettingsQuery(), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "att.message.settings", "Attendance settings", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes the attendance configuration of the company.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("settings", Name = "attendance.settings.update")]
    [ModuleAccess(OfficeModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SettingsUpdate([FromBody] JsonElement body, [FromServices] IValidator<SaveAttendanceSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AttendancePayload.SettingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "att.message.settings_saved", "Attendance settings saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Clocks in, starts or ends a break, or clocks out. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response: 201 for a new punch, 200 when it repeats one that exists.</returns>
    [HttpPost("clock", Name = "attendance.clock")]
    [ModuleAccess(SelfModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttPunchResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<AttPunchResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Clock([FromBody] JsonElement body, [FromServices] IValidator<RecordPunchCommand> validator, CancellationToken cancellationToken) =>
        PunchAsync(body, kind: null, validator, cancellationToken);

    /// <summary>Clocks in to start a shift. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The optional request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("clock-in", Name = "attendance.clock-in")]
    [ModuleAccess(SelfModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttPunchResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<AttPunchResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ClockIn([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RecordPunchCommand> validator, CancellationToken cancellationToken) =>
        PunchAsync(body, AttPunchKinds.ClockIn, validator, cancellationToken);

    /// <summary>Clocks out to end the shift. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The optional request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("clock-out", Name = "attendance.clock-out")]
    [ModuleAccess(SelfModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttPunchResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<AttPunchResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ClockOut([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RecordPunchCommand> validator, CancellationToken cancellationToken) =>
        PunchAsync(body, AttPunchKinds.ClockOut, validator, cancellationToken);

    /// <summary>Starts a break during an open shift. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The optional request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("break-start", Name = "attendance.break-start")]
    [ModuleAccess(SelfModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttPunchResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<AttPunchResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> BreakStart([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RecordPunchCommand> validator, CancellationToken cancellationToken) =>
        PunchAsync(body, AttPunchKinds.BreakStart, validator, cancellationToken);

    /// <summary>Ends the break and resumes work. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The optional request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("break-end", Name = "attendance.break-end")]
    [ModuleAccess(SelfModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttPunchResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<AttPunchResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> BreakEnd([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RecordPunchCommand> validator, CancellationToken cancellationToken) =>
        PunchAsync(body, AttPunchKinds.BreakEnd, validator, cancellationToken);

    /// <summary>Records the consent of the caller to the position check at the punch.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("gps-consent", Name = "attendance.gps-consent")]
    [ModuleAccess(SelfModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClockSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GpsConsent([FromBody] JsonElement body, [FromServices] IValidator<AcceptGpsConsentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AttendancePayload.ConsentAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "att.message.gps_consent_recorded", "Position consent recorded", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records the total duration of a day (simplified recording and waiver). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("simplified-daily", Name = "attendance.simplified-daily")]
    [ModuleAccess(SelfModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DailyTimeRecordDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SimplifiedDaily([FromBody] JsonElement body, [FromServices] IValidator<RecordSimplifiedDayCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AttendancePayload.DayAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "att.message.daily_entry_recorded", "Daily entry recorded", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the geofence sites.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("geofence-sites", Name = "attendance.geofence-sites.index")]
    [ModuleAccess(OfficeModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AttSiteDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SitesIndex(CancellationToken cancellationToken)
    {
        var query = new ListGeofenceSitesQuery(
            GridRequestReader.Read(Request.Query),
            Request.Query.ContainsKey("is_active") ? QueryBoolean("is_active") : null,
            QueryText("country_code"),
            QueryText("q"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("att.message.sites", "Geofence sites", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a geofence site.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("geofence-sites", Name = "attendance.geofence-sites.store")]
    [ModuleAccess(OfficeModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttSiteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SitesStore([FromBody] JsonElement body, [FromServices] IValidator<CreateGeofenceSiteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AttendancePayload.CreateSiteAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "att.message.site_saved", "Geofence site saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows a geofence site.</summary>
    /// <param name="id">The site.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("geofence-sites/{id:guid}", Name = "attendance.geofence-sites.show")]
    [ModuleAccess(OfficeModule)]
    [ProducesResponseType<ApiResponse<AttSiteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SitesShow(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGeofenceSiteQuery(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "att.message.site", "Geofence site", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a geofence site.</summary>
    /// <param name="id">The site.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("geofence-sites/{id:guid}", Name = "attendance.geofence-sites.update")]
    [ModuleAccess(OfficeModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttSiteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SitesUpdate(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateGeofenceSiteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AttendancePayload.UpdateSiteAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "att.message.site_saved", "Geofence site saved", cancellationToken).ConfigureAwait(false);
    }

    private static Guid ParseGuid(string raw, string key) =>
        Guid.TryParseExact(raw, "D", out var parsed) ? parsed : throw Invalid(key, $"The {key.Replace('_', ' ')} field must be a valid UUID.");

    private static RequestValidationException Invalid(string field, string message) =>
        new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [field] = [message] });

    private async Task<IActionResult> PunchAsync(JsonElement? body, string? kind, IValidator<RecordPunchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AttendancePayload.PunchAsync(body, kind, HttpContext.Connection.RemoteIpAddress?.ToString(), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return result.Duplicate
            ? await OkAsync(result, "att.message.clock_duplicate", "This punch was already recorded", cancellationToken).ConfigureAwait(false)
            : await CreatedAsync(result, "att.message.clock_recorded", "Punch recorded", cancellationToken).ConfigureAwait(false);
    }

    private string? QueryText(string key)
    {
        var raw = Request.Query[key].ToString();
        return raw.Length == 0 ? null : raw;
    }

    private Guid? QueryGuid(string key)
    {
        var raw = QueryText(key);
        return raw is null ? null : ParseGuid(raw, key);
    }

    private bool QueryBoolean(string key) =>
        QueryText(key) switch
        {
            "0" or "false" => false,
            "1" or "true" => true,
            _ => throw Invalid(key, $"The {key.Replace('_', ' ')} field must be true or false."),
        };

    private async Task<IActionResult> OkAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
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

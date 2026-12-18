// <copyright file="HumanResourcesTimeController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Working time recording (art. 46 LL, art. 73 OLL 1). The employee is the user: everyone reaches the own records,
/// the owners and administrators of the company reach all of them, so these routes need no access to the module.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class HumanResourcesTimeController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int EventsPerPage = 50;

    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>Clocks the own entry, break or exit now.  Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("hr/me/clock", Name = "hr.me.clock")]
    [ProducesResponseType<ApiResponse<ClockEventDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Clock([FromBody] JsonElement body, [FromServices] IValidator<RecordOwnClockEventCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimePayload.ClockAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.clock_event_recorded", "Clock event recorded", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the geolocation and privacy state of the own clock.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("hr/me/clock-settings", Name = "hr.me.clock-settings")]
    [ProducesResponseType<ApiResponse<ClockSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ClockSettings(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOwnClockSettingsQuery(), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.clock_settings", "Clock settings", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the own clock events, oldest first (read-only self-service access, CJEU C-55/18).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("hr/me/time/events", Name = "hr.me.time.events")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ClockEventDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> OwnEvents(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOwnClockEventsQuery(GridRequestReader.Read(Request.Query, EventsPerPage), QueryDate("from"), QueryDate("to")), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.clock_events", "Clock events", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the clock events of a user, oldest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("hr/time/events", Name = "hr.time.events.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ClockEventDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Events(CancellationToken cancellationToken)
    {
        var query = new ListTimeEventsQuery(GridRequestReader.Read(Request.Query, EventsPerPage), QueryGuid("employee_id"), QueryDate("from"), QueryDate("to"), QueryBoolean("include_deleted"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.time_events", "Time events", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Records a clock event: the own one now, or, for a manager, one in the past or for another employee. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("hr/time/events", Name = "hr.time.events.store")]
    [ProducesResponseType<ApiResponse<ClockEventDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreEvent([FromBody] JsonElement body, [FromServices] IValidator<RecordTimeEventCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimePayload.RecordAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.time_event_recorded", "Clock event recorded", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Corrects a clock event: the original is voided and a replacement is linked to it.</summary>
    /// <param name="id">The event.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPatch("hr/time/events/{id:guid}", Name = "hr.time.events.correct")]
    [ProducesResponseType<ApiResponse<ClockEventDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CorrectEvent(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CorrectTimeEventCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimePayload.CorrectAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_event_corrected", "Clock event corrected", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a clock event: it stays in the database with who deleted it and why.</summary>
    /// <param name="id">The event.</param>
    /// <param name="body">The reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("hr/time/events/{id:guid}", Name = "hr.time.events.destroy")]
    [ProducesResponseType<ApiResponse<ClockEventDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DestroyEvent(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<DeleteTimeEventCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimePayload.DeleteAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_event_deleted", "Clock event deleted", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates or corrects the working time of a day; correcting an existing day needs a reason.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("hr/time/daily-records", Name = "hr.time.daily-records.save")]
    [ProducesResponseType<ApiResponse<DailyTimeRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveDailyRecord([FromBody] JsonElement body, [FromServices] IValidator<SaveTimeDailyRecordCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimePayload.DailyRecordAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_daily_record_saved", "Daily record saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the public holidays of a canton and year.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="canton">The canton (the one of the time profile when missing).</param>
    /// <param name="year">The year (the current one when missing).</param>
    /// <returns>The response.</returns>
    /// <exception cref="RequestValidationException">The year is not a number.</exception>
    [HttpGet("hr/time/holidays", Name = "hr.time.holidays")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TimeHolidayDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Holidays(CancellationToken cancellationToken, [FromQuery] string? canton = null, [FromQuery] string? year = null)
    {
        var text = canton?.Trim() ?? string.Empty;
        var number = ParseInt(year);
        if (!string.IsNullOrWhiteSpace(year) && number is null)
        {
            throw Invalid(nameof(year), "The year field must be an integer.");
        }

        var result = await mediator.Send(new ListTimeHolidaysQuery(text.Length == 0 ? null : text.ToUpperInvariant(), number), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_holidays", "Public holidays", cancellationToken).ConfigureAwait(false);
    }

    private static RequestValidationException Invalid(string field, string message) =>
        new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [field] = [message] });

    private static Guid? ParseGuid(string raw) => Guid.TryParseExact(raw, "D", out var parsed) ? parsed : null;

    private static DateOnly? ParseDate(string raw) =>
        DateOnly.TryParseExact(raw, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed : null;

    private static int? ParseInt(string? raw) =>
        int.TryParse(raw, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;

    private Guid? QueryGuid(string key) => Read(key, ParseGuid, $"The {key.Replace('_', ' ')} field must be a valid UUID.");

    private DateOnly? QueryDate(string key) => Read(key, ParseDate, $"The {key} field must match the format Y-m-d.");

    private bool QueryBoolean(string key) =>
        Request.Query[key].ToString() switch
        {
            "" or "0" or "false" => false,
            "1" or "true" => true,
            _ => throw Invalid(key, $"The {key.Replace('_', ' ')} field must be true or false."),
        };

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

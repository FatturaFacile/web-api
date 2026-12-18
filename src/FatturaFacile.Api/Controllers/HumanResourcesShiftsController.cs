// <copyright file="HumanResourcesShiftsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.HumanResources.Shifts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Shift planning: shift types, sequences with their assignments, exceptions, staffing needs, the draft shifts and their generation
/// from the sequences, the board with its staffing coverage and the findings of the Swiss working time rules, the publication to
/// the employees and the absence plan. Reading needs access to the human resources module; changing needs write access.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr")]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class HumanResourcesShiftsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";
    private const int ConfigurationPerPage = 200;
    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>Lists the shift types of the company and the shared ones, by code.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("shift-types", Name = "hr.shift-types.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ShiftTypeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Types(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListShiftTypesQuery(GridRequestReader.Read(Request.Query, ConfigurationPerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.shift_types", "Shift types", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a working, absence or on-call shift type. Times are local to Europe/Zurich; an end at or before the start falls on the
    /// next day. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("shift-types", Name = "hr.shift-types.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShiftTypeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreType([FromBody] JsonElement body, [FromServices] IValidator<CreateShiftTypeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrShiftPayload.TypeAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.shift_type_saved", "Shift type saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a shift type of the company. Shared types are read-only (403). Existing shifts keep their instants.</summary>
    /// <param name="id">The shift type.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("shift-types/{id:guid}", Name = "hr.shift-types.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShiftTypeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateType(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateShiftTypeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrShiftPayload.TypeChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.shift_type_saved", "Shift type saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the shift sequences with their assignments, by name.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("shift-sequences", Name = "hr.shift-sequences.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ShiftSequenceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Sequences(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListShiftSequencesQuery(GridRequestReader.Read(Request.Query, ConfigurationPerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.shift_sequences", "Shift sequences", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a rotation, a weekly pattern without Sundays or weekends, or a manual sequence. "steps" lists shift type ids; null is a
    /// free day. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("shift-sequences", Name = "hr.shift-sequences.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShiftSequenceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreSequence([FromBody] JsonElement body, [FromServices] IValidator<CreateShiftSequenceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrShiftPayload.SequenceAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.shift_sequence_saved", "Shift sequence saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Makes an employee follow a sequence for a period; "offset_days" starts the rotation further on. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("shift-sequences/assignments", Name = "hr.shift-sequences.assign")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShiftSequenceAssignmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Assign([FromBody] JsonElement body, [FromServices] IValidator<AssignShiftSequenceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrShiftPayload.AssignAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.shift_sequence_assigned", "Shift sequence assigned", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Departs from the sequences on a day, for an employee, a department or the company. Without "shift_type_id" the day stays free.
    /// It is applied at the next generation. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("shift-exceptions", Name = "hr.shift-exceptions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShiftExceptionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreException([FromBody] JsonElement body, [FromServices] IValidator<CreateShiftExceptionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrShiftPayload.ExceptionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.shift_exception_saved", "Shift exception saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sets how many people a department needs on a shift type on weekdays, weekends or holidays. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("staffing-needs", Name = "hr.staffing-needs.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StaffingNeedDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreNeed([FromBody] JsonElement body, [FromServices] IValidator<CreateStaffingNeedCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrShiftPayload.NeedAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.staffing_need_saved", "Staffing need saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the board: days, employees with their draft and published shifts, staffing coverage against the needs, and the findings of
    /// the working time rules. Query: "from" and "to" (at most a year), "department_id" and "canton".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("shifts/board", Name = "hr.shifts.board")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ShiftBoardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Board(CancellationToken cancellationToken)
    {
        var query = new GetShiftBoardQuery(QueryDate("from"), QueryDate("to"), QueryGuid("department_id"), QueryText("canton"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.shift_board", "Shift board", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates draft shifts from the sequences and the exceptions. It replaces the drafts of an earlier generation; manual and published
    /// shifts and the days of approved leave stay. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("shifts/generate", Name = "hr.shifts.generate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShiftGenerationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Generate([FromBody] JsonElement body, [FromServices] IValidator<GenerateShiftsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrShiftPayload.GenerateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.shifts_generated", "Shifts generated", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Publishes the drafts of a period to the employees. Blocking findings of the working time rules answer 422 unless
    /// "acknowledgement_reason" is given. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("shifts/publish", Name = "hr.shifts.publish")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShiftPublicationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Publish([FromBody] JsonElement body, [FromServices] IValidator<PublishShiftsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrShiftPayload.PublishAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.shifts_published", "Shifts published", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Places a draft shift by hand. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("shifts", Name = "hr.shifts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShiftDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreShift([FromBody] JsonElement body, [FromServices] IValidator<CreateShiftCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrShiftPayload.ShiftAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.shift_saved", "Shift saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a shift. A published shift goes back to draft and leaves the plan of the employee until the next publication.</summary>
    /// <param name="id">The shift.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("shifts/{id:guid}", Name = "hr.shifts.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShiftDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateShift(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateShiftCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrShiftPayload.ShiftChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.shift_saved", "Shift saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Removes a shift from the plan (soft delete).</summary>
    /// <param name="id">The shift.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("shifts/{id:guid}", Name = "hr.shifts.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyShift(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteShiftCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Reads who is away, day by day: approved leave and published absence shifts. Query: "from" and "to" (at most a year) and "department_id".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("absence-plan", Name = "hr.absence-plan")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AbsencePlanEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AbsencePlan(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAbsencePlanQuery(QueryDate("from"), QueryDate("to"), QueryGuid("department_id")), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.absence_plan", "Absence plan", cancellationToken).ConfigureAwait(false);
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

    private async Task<IActionResult> CreatedAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}

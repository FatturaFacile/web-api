// <copyright file="AttendanceCorrectionsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The correction requests (giustificativo di mancata timbratura) and the manual entry of punches. The employees file and read their own
/// requests with the module "attendance_self"; the personnel office (module "attendance") decides them and enters punches for others.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/attendance")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AttendanceCorrectionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string SelfModule = "attendance_self";
    private const string OfficeModule = "attendance";

    /// <summary>Lists the correction requests: the own ones, or every one for the personnel office (status and employee_id filters).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("corrections", Name = "attendance.corrections.index")]
    [ModuleAccess(SelfModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AttCorrectionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListCorrectionsQuery(GridRequestReader.Read(Request.Query), AttendanceQuery.Uuid(Request.Query, "employee_id"), AttendanceQuery.Text(Request.Query, "status"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("att.message.corrections", "Correction requests", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Justifies a missing or wrong punch; the personnel office may file it for another employee. The log stays untouched until the request
    /// is approved. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("corrections", Name = "attendance.corrections.store")]
    [ModuleAccess(SelfModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttCorrectionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<RequestCorrectionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AttendanceTimesheetPayload.CorrectionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "att.message.correction_requested", "Correction requested", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Approves a correction request: the manual punch is written to the log. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("corrections/{id:guid}/approve", Name = "attendance.corrections.approve")]
    [ModuleAccess(OfficeModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttCorrectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApproveCorrectionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("att.message.correction_approved", "Correction approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Rejects a correction request with a reason. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("corrections/{id:guid}/reject", Name = "attendance.corrections.reject")]
    [ModuleAccess(OfficeModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttCorrectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RejectCorrectionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AttendanceTimesheetPayload.RejectionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("att.message.correction_rejected", "Correction rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Enters a missed or wrong punch for an employee (personnel office, reason mandatory, written to the history). Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("manual-entry", Name = "attendance.manual-entry")]
    [ModuleAccess(OfficeModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttManualEntryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ManualEntry([FromBody] JsonElement body, [FromServices] IValidator<RecordManualEntryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AttendanceTimesheetPayload.ManualEntryAsync(body, HttpContext.Connection.RemoteIpAddress?.ToString(), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "att.message.manual_entry_recorded", "Manual entry recorded", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> CreatedAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}

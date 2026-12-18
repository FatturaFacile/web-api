// <copyright file="AttendanceProfilesController.cs" company="Fattura Facile">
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
/// The labour regime profiles of the employees: labour law, recording regime, contract hours, telework and meal voucher rules, geofence and
/// badge. The personnel office (module "attendance") reads and changes them.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/attendance/profiles")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AttendanceProfilesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string OfficeModule = "attendance";

    /// <summary>Lists the saved profiles (jurisdiction or country_regime, seco_regime filters).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "attendance.profiles.index")]
    [ModuleAccess(OfficeModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AttProfileDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListProfilesQuery(
            GridRequestReader.Read(Request.Query),
            AttendanceQuery.Text(Request.Query, "jurisdiction") ?? AttendanceQuery.Text(Request.Query, "country_regime"),
            AttendanceQuery.Text(Request.Query, "seco_regime"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("att.message.profiles", "Attendance profiles", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows the profile of an employee: the saved one, or the defaults of the company when none was saved.</summary>
    /// <param name="employeeId">The person, the user of the employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{employeeId:guid}", Name = "attendance.profiles.show")]
    [ModuleAccess(OfficeModule)]
    [ProducesResponseType<ApiResponse<AttProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid employeeId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProfileQuery(employeeId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("att.message.profile", "Attendance profile", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves the profile of an employee; the fields that are not sent keep their value. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="employeeId">The person, the user of the employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{employeeId:guid}", Name = "attendance.profiles.save")]
    [ModuleAccess(OfficeModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Save(Guid employeeId, [FromBody] JsonElement body, [FromServices] IValidator<SaveProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AttendanceOfficePayload.ProfileAsync(employeeId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("att.message.profile_saved", "Attendance profile saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

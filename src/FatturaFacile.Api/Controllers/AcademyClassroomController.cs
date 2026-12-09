// <copyright file="AcademyClassroomController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Academy;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Academy.Classroom;
using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Classroom cohorts: a teacher creates one, students join with the code, the teacher follows them on the dashboard.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/academy/classroom")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AcademyClassroomController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Creates a cohort led by the caller. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The cohort fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cohort with its join code.</returns>
    [HttpPost("cohorts", Name = "academy.classroom.cohorts.store")]
    [ModuleAccess(AcademyModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClassroomCohortDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateClassroomCohortCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AcademyPayload.CreateCohortAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var cohort = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("academy.messages.cohort_created", "Cohort created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(cohort, message));
    }

    /// <summary>Enrolls the caller in the cohort of the tenant with the join code.</summary>
    /// <param name="body">The join code.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The enrollment.</returns>
    [HttpPost("join", Name = "academy.classroom.join")]
    [ModuleAccess(AcademyModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClassroomEnrollmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Join([FromBody] JsonElement body, [FromServices] IValidator<JoinClassroomCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AcademyPayload.JoinAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var enrollment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("academy.messages.enrolled", "Enrolled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(enrollment, message));
    }

    /// <summary>Gets the students of a cohort; only its teacher and the owners and administrators can.</summary>
    /// <param name="cohortId">The cohort.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    [HttpGet("cohorts/{cohortId:guid}/dashboard", Name = "academy.classroom.dashboard")]
    [ModuleAccess(AcademyModule.Name)]
    [ProducesResponseType<ApiResponse<ClassroomDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Dashboard(Guid cohortId, CancellationToken cancellationToken)
    {
        var dashboard = await mediator.Send(new GetClassroomDashboardQuery(cohortId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("academy.messages.loaded", "Success", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dashboard, message));
    }
}

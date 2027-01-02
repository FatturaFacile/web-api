// <copyright file="CrmAutomationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Automation;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Marketing automation: sequences, enrolments and the step log.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmAutomationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "crm";
    private const string Sequence = "automation_sequence";
    private const string Enrollment = "automation_enrollment";

    /// <summary>Lists the sequences.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("automation-sequences")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListSequences(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmAutomationSequencesQuery(), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "retrieved", Sequence, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads a sequence.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("automation-sequences/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowSequence(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmAutomationSequencesQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result[0], "retrieved", Sequence, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a sequence.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("automation-sequences")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreSequence([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmAutomationSequenceCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Sequence, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/automation-sequences/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Changes a sequence.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("automation-sequences/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateSequence(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmAutomationSequenceCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Sequence, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a sequence.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("automation-sequences/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroySequence(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmAutomationSequenceCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Enrols a contact or lead.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("automation-sequences/{id:guid}/enroll")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Enroll(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<EnrollCrmAutomationCommand>(body) with { SequenceId = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Enrollment, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/automation-enrollments/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Lists the enrolments of a sequence.</summary>
    /// <param name="id">The record.</param>
    /// <param name="status">The status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("automation-sequences/{id:guid}/enrollments")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListEnrollments(Guid id, [FromQuery] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmAutomationEnrollmentsQuery(id, status), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "retrieved", Enrollment, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Runs the due steps.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("automation-sequences/run")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Run(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RunCrmAutomationCommand(), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Sequence, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Takes an enrolment out of its sequence.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("automation-enrollments/{id:guid}/exit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Exit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExitCrmAutomationEnrollmentCommand(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Enrollment, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the executed steps of an enrolment.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("automation-enrollments/{id:guid}/logs")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListLogs(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmAutomationStepLogsQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "retrieved", Enrollment, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync<T>(T result, string verb, string resource, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(result, await messages.ForResourceAsync(verb, resource, cancellationToken).ConfigureAwait(false)));
}

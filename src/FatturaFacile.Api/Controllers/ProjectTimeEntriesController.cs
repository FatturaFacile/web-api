// <copyright file="ProjectTimeEntriesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProjectManagement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Hours logged one by one on projects and their approval, module "projects".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/projects")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProjectTimeEntriesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "projects";
    private const int PerPage = 15;

    /// <summary>Lists the hours of a project, latest day first.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/timesheets", Name = "projects.timesheets.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TimeEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;

        // An identifier that is not a UUID matches nothing.
        static Guid ParseId(string value) => Guid.TryParse(value, out var parsed) ? parsed : Guid.Empty;
        Guid? person = Text("user_id") is { } raw ? ParseId(raw) : null;
        var query = new ListTimeEntriesQuery(id, GridRequestReader.Read(Request.Query, PerPage), Text("status"), person, Text("from"), Text("to"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("prj.message.time_entries", "Hours", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Logs hours as a draft, or submitted when asked.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/timesheets", Name = "projects.timesheets.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TimeEntryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<LogTimeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectTimeEntryPayload.LogAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.time_entry_logged", "Hours logged", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Corrects a draft or rejected entry.</summary>
    /// <param name="entryId">The entry.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("timesheets/{entryId:guid}", Name = "projects.timesheets.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TimeEntryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid entryId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateTimeEntryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectTimeEntryPayload.UpdateAsync(entryId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.time_entry_updated", "Hours updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a draft or rejected entry.</summary>
    /// <param name="entryId">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("timesheets/{entryId:guid}", Name = "projects.timesheets.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid entryId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteTimeEntryCommand(entryId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.time_entry_deleted", "Hours deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Sends one entry for approval.</summary>
    /// <param name="entryId">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("timesheets/{entryId:guid}/submit", Name = "projects.timesheets.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TimeEntryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Submit(Guid entryId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SubmitTimeEntryCommand(entryId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.time_entry_submitted", "Hours submitted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Approves a submitted entry and books its labour cost.</summary>
    /// <param name="entryId">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("timesheets/{entryId:guid}/approve", Name = "projects.timesheets.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TimeEntryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Approve(Guid entryId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApproveTimeEntryCommand(entryId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.time_entry_approved", "Hours approved and labour cost booked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Sends a submitted entry back with the reason.</summary>
    /// <param name="entryId">The entry.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("timesheets/{entryId:guid}/reject", Name = "projects.timesheets.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TimeEntryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(
        Guid entryId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RejectTimeEntryCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ProjectTimeEntryPayload.RejectAsync(entryId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.time_entry_rejected", "Hours rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

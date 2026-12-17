// <copyright file="QualityComplaintsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Quality;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Quality.Complaints;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Customer complaints of the quality management system.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/quality/complaints")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityComplaintsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality";

    private static readonly string[] Flags = ["1", "true", "on", "yes"];

    /// <summary>Lists the complaints.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "quality.complaints.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ComplaintDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
        Guid? owner = null;
        if (Text("owner_id") is { } sent)
        {
            // An unreadable identifier matches nothing.
            owner = Guid.TryParse(sent, out var parsed) ? parsed : Guid.Empty;
        }

        var open = Text("open") is { } flag && Flags.Contains(flag, StringComparer.OrdinalIgnoreCase);
        var query = new ListComplaintsQuery(GridRequestReader.Read(Request.Query), Text("status"), Text("severity"), owner, open);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("quality.message.complaints", "Complaints", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Registers a complaint.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "quality.complaints.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ComplaintDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateComplaintCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityComplaintPayload.CreationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.complaint_saved", "Complaint saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a complaint.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "quality.complaints.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ComplaintDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetComplaintQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.complaint", "Complaint", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes an open complaint.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "quality.complaints.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ComplaintDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateComplaintCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityComplaintPayload.ChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(command, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Starts the investigation.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/investigate", Name = "quality.complaints.investigate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ComplaintDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Investigate(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<InvestigateComplaintCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityComplaintPayload.InvestigationAsync(id, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(command, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records the root cause.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/root-cause", Name = "quality.complaints.root-cause")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ComplaintDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RootCause(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordComplaintRootCauseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityComplaintPayload.RootCauseAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(command, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Raises a non-conformity from the complaint.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/raise-nonconformity", Name = "quality.complaints.raise-nonconformity")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ComplaintDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> OpenNonconformity(Guid id, CancellationToken cancellationToken)
    {
        var title = await messages.TranslateAsync("quality.complaint.nonconformity_title", "Complaint :number from :customer", cancellationToken).ConfigureAwait(false);
        return await SavedAsync(new RaiseComplaintNonconformityCommand(id, title), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Links a non-conformity or an action.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/link", Name = "quality.complaints.link")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ComplaintDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Link(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<LinkComplaintCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityComplaintPayload.LinkAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(command, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records the reply to the customer.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/reply", Name = "quality.complaints.reply")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ComplaintDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reply(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReplyComplaintCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityComplaintPayload.ReplyAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(command, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Rejects the complaint.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/reject", Name = "quality.complaints.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ComplaintDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RejectComplaintCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityComplaintPayload.RejectionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(command, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Closes the complaint.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/close", Name = "quality.complaints.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ComplaintDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<CloseComplaintCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityComplaintPayload.ClosureAsync(id, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(command, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> SavedAsync(IRequest<ComplaintDto> command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.complaint_saved", "Complaint saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

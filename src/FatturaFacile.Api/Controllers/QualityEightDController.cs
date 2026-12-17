// <copyright file="QualityEightDController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Quality;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Quality.EightD;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The 8D investigations of the quality module; the records are the 8D reports of quality maintenance.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/quality/eight-d")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityEightDController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality";

    /// <summary>Lists the investigations (filter by status, discipline, ncr_id, lead_owner_id).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The investigations.</returns>
    [HttpGet(Name = "qi.eight-d.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<QualityEightDDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
        Guid? Id(string key) => Guid.TryParse(Text(key), out var id) ? id : null;
        var query = new ListQualityEightDsQuery(GridRequestReader.Read(Request.Query), Text("status"), Text("discipline"), Id("lead_owner_id"), Id("ncr_id"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("quality.message.eight_d_list", "8D investigations", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Opens an investigation for one or more NCRs.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The investigation.</returns>
    [HttpPost(Name = "qi.eight-d.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QualityEightDDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<OpenQualityEightDCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityEightDPayload.OpeningAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.eight_d_saved", "8D investigation saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets an investigation with its NCRs and tasks.</summary>
    /// <param name="id">The investigation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The investigation with its links.</returns>
    [HttpGet("{id:guid}", Name = "qi.eight-d.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<QualityEightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetQualityEightDQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.eight_d", "8D investigation", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the content of the disciplines of an open investigation.</summary>
    /// <param name="id">The investigation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved investigation.</returns>
    [HttpPut("{id:guid}", Name = "qi.eight-d.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QualityEightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateQualityEightDCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityEightDPayload.ChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Links one more NCR.</summary>
    /// <param name="id">The investigation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved investigation.</returns>
    [HttpPost("{id:guid}/ncrs", Name = "qi.eight-d.ncrs")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QualityEightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> LinkNcr(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<LinkQualityEightDNcrCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityEightDPayload.LinkAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Adds a containment, corrective or preventive task.</summary>
    /// <param name="id">The investigation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved investigation.</returns>
    [HttpPost("{id:guid}/actions", Name = "qi.eight-d.actions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QualityEightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddAction(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddQualityEightDActionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityEightDPayload.ActionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a task.</summary>
    /// <param name="id">The investigation.</param>
    /// <param name="actionId">The task.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved investigation.</returns>
    [HttpPut("{id:guid}/actions/{actionId:guid}", Name = "qi.eight-d.actions.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QualityEightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateAction(Guid id, Guid actionId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateQualityEightDActionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityEightDPayload.ActionChangeAsync(id, actionId, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Removes a task.</summary>
    /// <param name="id">The investigation.</param>
    /// <param name="actionId">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved investigation.</returns>
    [HttpDelete("{id:guid}/actions/{actionId:guid}", Name = "qi.eight-d.actions.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QualityEightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RemoveAction(Guid id, Guid actionId, CancellationToken cancellationToken)
    {
        var command = new RemoveQualityEightDActionCommand(id, actionId);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Moves to the next discipline once the current one is complete.</summary>
    /// <param name="id">The investigation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved investigation.</returns>
    [HttpPost("{id:guid}/advance", Name = "qi.eight-d.advance")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QualityEightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Advance(Guid id, CancellationToken cancellationToken)
    {
        var command = new AdvanceQualityEightDCommand(id);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Verifies the effectiveness at D8: effective closes, not effective reopens.</summary>
    /// <param name="id">The investigation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved investigation.</returns>
    [HttpPost("{id:guid}/verify", Name = "qi.eight-d.verify")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QualityEightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Verify(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<VerifyQualityEightDCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityEightDPayload.VerificationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> SavedAsync(QualityEightDDto result, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("quality.message.eight_d_saved", "8D investigation saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

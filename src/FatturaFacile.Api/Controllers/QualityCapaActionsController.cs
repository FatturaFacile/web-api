// <copyright file="QualityCapaActionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Quality;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Quality.Capa;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Corrective and preventive actions (CAPA).</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized response messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/quality/capa-actions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityCapaActionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality";

    /// <summary>Lists the actions by due date.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The actions.</returns>
    [HttpGet(Name = "quality.capa.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CapaActionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCapaActionsQuery(GridRequestReader.Read(Request.Query), Filters()), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("quality.message.capa_actions", "Corrective and preventive actions", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Raises an action.</summary>
    /// <param name="body">The action.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the action.</returns>
    [HttpPost(Name = "quality.capa.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CapaActionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCapaActionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityCapaPayload.CreationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Gets an action.</summary>
    /// <param name="id">The action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the action.</returns>
    [HttpGet("{id:guid}", Name = "quality.capa.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CapaActionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCapaActionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.capa_action", "Action", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes an open or running action.</summary>
    /// <param name="id">The action.</param>
    /// <param name="body">The changes.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the action.</returns>
    [HttpPut("{id:guid}", Name = "quality.capa.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CapaActionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCapaActionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityCapaPayload.ChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Starts an open action.</summary>
    /// <param name="id">The action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the action.</returns>
    [HttpPost("{id:guid}/start", Name = "quality.capa.start")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CapaActionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Start(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new StartCapaActionCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Records that an action was carried out.</summary>
    /// <param name="id">The action.</param>
    /// <param name="body">The optional completion data.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the action.</returns>
    [HttpPost("{id:guid}/complete", Name = "quality.capa.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CapaActionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Complete(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<CompleteCapaActionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityCapaPayload.CompletionAsync(id, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Records the effectiveness check of a completed action.</summary>
    /// <param name="id">The action.</param>
    /// <param name="body">The result.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the action.</returns>
    [HttpPost("{id:guid}/verify-effectiveness", Name = "quality.capa.verify-effectiveness")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CapaActionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> VerifyEffectiveness(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<VerifyCapaEffectivenessCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityCapaPayload.VerificationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Plans the effectiveness check of an action.</summary>
    /// <param name="id">The action.</param>
    /// <param name="body">The plan.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the action.</returns>
    [HttpPost("{id:guid}/schedule-verification", Name = "quality.capa.schedule-verification")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CapaActionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ScheduleVerification(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ScheduleCapaVerificationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityCapaPayload.ScheduleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Cancels an action.</summary>
    /// <param name="id">The action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the action.</returns>
    [HttpPost("{id:guid}/cancel", Name = "quality.capa.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CapaActionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelCapaActionCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> SavedAsync(CancellationToken cancellationToken) =>
        messages.TranslateAsync("quality.message.capa_action_saved", "Action saved", cancellationToken);

    private CapaFilters Filters()
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
        bool Flag(string key) => Request.Query[key].ToString() switch { "1" or "true" or "on" or "yes" => true, _ => false };

        return new CapaFilters
        {
            Status = Text("status"),
            Type = Text("type"),
            NonconformityId = Text("nonconformity_id"),
            OwnerId = Text("owner_id"),
            Search = Text("q"),
            Overdue = Flag("overdue"),
            PendingVerification = Flag("pending_verification"),
            VerificationOverdue = Flag("verification_overdue"),
        };
    }
}

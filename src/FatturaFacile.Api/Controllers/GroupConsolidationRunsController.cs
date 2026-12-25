// <copyright file="GroupConsolidationRunsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.GroupConsolidation;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.GroupConsolidation;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Validation, translation, execution and journals of a consolidation.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GroupConsolidationRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GroupConsolidationRunsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The pre-run checks.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/validation", Name = "group-consolidation.runs.validation")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<ConsolidationValidationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Validation(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetConsolidationValidationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The translation worksheets of the last run; "lines=1" adds the rows.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/translation", Name = "group-consolidation.runs.translation")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TranslationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Translation(Guid id, CancellationToken cancellationToken)
    {
        var flag = new QueryReader(Request.Query).ReadText("lines");
        var includeLines = string.Equals(flag, "1", StringComparison.Ordinal) || string.Equals(flag, "true", StringComparison.OrdinalIgnoreCase);
        var result = await mediator.Send(new GetTranslationQuery(id, includeLines), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Runs the consolidation.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("perimeters/{id:guid}/execute", Name = "group-consolidation.runs.execute")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExecutionResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> Execute(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ExecuteConsolidationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GroupConsolidationPayload.ExecuteAsync(id, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("EXECUTED", "The consolidation was run.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Finalizes an executed perimeter; "force" accepts unresolved differences.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("perimeters/{id:guid}/finalize", Name = "group-consolidation.runs.finalize")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ModuleAccess(GroupConsolidationModules.Approval, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PerimeterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> Finalize(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<FinalizePerimeterCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GroupConsolidationPayload.FinalizeAsync(id, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("FINALIZED", "The consolidation was finalized.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reopens a finalized perimeter.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("perimeters/{id:guid}/reopen", Name = "group-consolidation.runs.reopen")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ModuleAccess(GroupConsolidationModules.Approval, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PerimeterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> Reopen(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReopenPerimeterCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("REOPENED", "The consolidation was reopened.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The journals of a perimeter, filtered by "phase".</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/journals", Name = "group-consolidation.journals.index")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<JournalDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Journals(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListJournalsQuery(id, new QueryReader(Request.Query).ReadText("phase")), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LISTED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Books a manual adjustment.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("perimeters/{id:guid}/journals", Name = "group-consolidation.journals.store")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JournalDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> StoreJournal(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateJournalCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GroupConsolidationPayload.JournalAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("JOURNAL_SAVED", "The journal was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>A journal with its lines.</summary>
    /// <param name="journalId">The journal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("journals/{journalId:guid}", Name = "group-consolidation.journals.show")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<JournalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowJournal(Guid journalId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetJournalQuery(journalId), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes a manual adjustment.</summary>
    /// <param name="journalId">The journal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("journals/{journalId:guid}", Name = "group-consolidation.journals.destroy")]
    [ModuleAccess(GroupConsolidationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(GroupConsolidationRoutes.CsrfCategory, GroupConsolidationRoutes.CsrfRule, Justification = GroupConsolidationRoutes.CsrfJustification)]
    public async Task<IActionResult> DestroyJournal(Guid journalId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteJournalCommand(journalId), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("JOURNAL_DELETED", "The journal was deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("CONS.MSG." + key, fallback, cancellationToken);
}

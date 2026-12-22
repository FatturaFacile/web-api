// <copyright file="AssistantThreadsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Assistant;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Assistant.Commands;
using FatturaFacile.Application.Assistant.Dtos;
using FatturaFacile.Application.Assistant.Queries;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Conversations of the caller with the assistant, and feedback on individual answers.
/// A user only ever sees their own threads and answers.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/assistant")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssistantThreadsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Rates one of the caller's own answers as helpful or not, with an optional comment.
    /// </summary>
    /// <param name="id">The log identifier.</param>
    /// <param name="body">The rating and optional comment.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated log entry.</returns>
    [HttpPost("logs/{id:guid}/feedback", Name = "assistant.logs.feedback")]
    [ModuleAccess(AssistantController.Module)]
    [ProducesResponseType<ApiResponse<AssistantLogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Feedback(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<RateAssistantLogCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await AssistantPayload.FeedbackAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var log = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assistant.message.feedback_saved", "Feedback saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(log, message));
    }

    /// <summary>
    /// Lists the caller's latest conversation threads, most recently active first (up to 50).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The caller's threads.</returns>
    [HttpGet("threads", Name = "assistant.threads.index")]
    [ModuleAccess(AssistantController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AssistantThreadDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var threads = await mediator.Send(new ListAssistantThreadsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assistant.message.threads_loaded", "Conversations retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(threads, message));
    }

    /// <summary>
    /// Shows one of the caller's conversation threads with its questions, oldest first.
    /// </summary>
    /// <param name="id">The thread identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The thread with its questions.</returns>
    [HttpGet("threads/{id:guid}", Name = "assistant.threads.show")]
    [ModuleAccess(AssistantController.Module)]
    [ProducesResponseType<ApiResponse<AssistantThreadDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var thread = await mediator.Send(new GetAssistantThreadQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assistant.message.thread_loaded", "Conversation retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(thread, message));
    }

    /// <summary>
    /// Soft-deletes one of the caller's conversation threads; question logs are retained for audit.
    /// </summary>
    /// <param name="id">The thread identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Confirmation message.</returns>
    [HttpDelete("threads/{id:guid}", Name = "assistant.threads.destroy")]
    [ModuleAccess(AssistantController.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteAssistantThreadCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assistant.message.thread_deleted", "Conversation deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }
}

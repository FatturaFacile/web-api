// <copyright file="CollaborationCommentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Collaboration;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Collaboration;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Comments with mentions on records, and the activity timeline of a record.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CollaborationRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CollaborationCommentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the comments of a record, newest first.</summary>
    /// <param name="type">The record type key.</param>
    /// <param name="recordId">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of comments.</returns>
    [HttpGet("records/{type}/{recordId:guid}/comments", Name = "collaboration.comments.index")]
    [ModuleAccess(CollaborationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CollabCommentDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(string type, Guid recordId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRecordCommentsQuery(type, recordId, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("collaboration.messages.comments_listed", "Comments loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Comments a record. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="type">The record type key.</param>
    /// <param name="recordId">The record.</param>
    /// <param name="input">The comment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new comment.</returns>
    [HttpPost("records/{type}/{recordId:guid}/comments", Name = "collaboration.comments.store")]
    [ModuleAccess(CollaborationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CollabCommentDto>>(StatusCodes.Status201Created)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create(string type, Guid recordId, [FromBody] CollabCommentInput input, CancellationToken cancellationToken)
    {
        var comment = await mediator.Send(new CreateRecordCommentCommand(type, recordId, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration.messages.comment_created", "Comment added.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(comment, message));
    }

    /// <summary>Edits a comment of the signed-in member.</summary>
    /// <param name="id">The comment.</param>
    /// <param name="input">The new content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The edited comment.</returns>
    [HttpPut("comments/{id:guid}", Name = "collaboration.comments.update")]
    [ModuleAccess(CollaborationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CollabCommentDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] CollabCommentInput input, CancellationToken cancellationToken)
    {
        var comment = await mediator.Send(new UpdateCommentCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration.messages.comment_updated", "Comment updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(comment, message));
    }

    /// <summary>Deletes a comment.</summary>
    /// <param name="id">The comment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("comments/{id:guid}", Name = "collaboration.comments.destroy")]
    [ModuleAccess(CollaborationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCommentCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists what happened to a record, newest first.</summary>
    /// <param name="type">The record type key.</param>
    /// <param name="recordId">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of audit ledger entries.</returns>
    [HttpGet("records/{type}/{recordId:guid}/activity", Name = "collaboration.activity.index")]
    [ModuleAccess(CollaborationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CollaborationActivityDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Activity(string type, Guid recordId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRecordActivityQuery(type, recordId, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("collaboration.messages.activity_listed", "Activity loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}

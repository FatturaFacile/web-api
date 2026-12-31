// <copyright file="CommunicationConversationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Communication;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The inbox: conversations of every channel, their assignment, state and replies.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CommunicationRoutes.Root + "/conversations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CommunicationConversationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the members a conversation can be assigned to.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members by name.</returns>
    [HttpGet("~/" + CommunicationRoutes.Root + "/assignees", Name = "communication.assignees")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OmniOperatorDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Assignees(CancellationToken cancellationToken)
    {
        var members = await mediator.Send(new ListCommunicationAssigneesQuery(), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(members, "communication.messages.assignees_listed", "Operators loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the conversations, latest activity first.</summary>
    /// <param name="status">Only in this state.</param>
    /// <param name="channel">Only of this channel.</param>
    /// <param name="assignedTo">Only of this member, or "none".</param>
    /// <param name="unread">Only with unread messages when true.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of conversations, or the values of a column.</returns>
    [HttpGet(Name = "communication.conversations.index")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConversationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> List(
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "channel")] string? channel,
        [FromQuery(Name = "assigned_to")] string? assignedTo,
        [FromQuery(Name = "unread")] string? unread,
        CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var result = await mediator.Send(new ListConversationsQuery(grid, status, channel, assignedTo, unread), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("communication.messages.conversations_listed", "Conversations loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Records a message received on a channel, by hand or from a poller. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="input">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the stored message.</returns>
    [HttpPost("inbound", Name = "communication.conversations.inbound")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConversationMessageDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Receive([FromBody] InboundMessageInput input, CancellationToken cancellationToken)
    {
        var recorded = await mediator.Send(new ReceiveInboundMessageCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.message_received", "Message recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(recorded, message));
    }

    /// <summary>Shows a conversation with its messages in order of time.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conversation.</returns>
    [HttpGet("{id:guid}", Name = "communication.conversations.show")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<ConversationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var conversation = await mediator.Send(new GetConversationQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(conversation, "communication.messages.conversation_loaded", "Conversation loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Assigns a conversation to a member; a null user unassigns it.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conversation.</returns>
    [HttpPost("{id:guid}/assign", Name = "communication.conversations.assign")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConversationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Assign(Guid id, [FromBody] AssignConversationInput input, CancellationToken cancellationToken)
    {
        var conversation = await mediator.Send(new AssignConversationCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(conversation, "communication.messages.conversation_assigned", "Conversation assigned.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Marks a conversation as read.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conversation.</returns>
    [HttpPost("{id:guid}/read", Name = "communication.conversations.read")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConversationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Read(Guid id, CancellationToken cancellationToken)
    {
        var conversation = await mediator.Send(new MarkConversationReadCommand(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(conversation, "communication.messages.conversation_read", "Conversation marked as read.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sends a reply on the channel of the conversation. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The reply.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the message; its delivery status tells whether the provider accepted it.</returns>
    [HttpPost("{id:guid}/reply", Name = "communication.conversations.reply")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConversationMessageDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Reply(Guid id, [FromBody] ReplyConversationInput input, CancellationToken cancellationToken)
    {
        var sent = await mediator.Send(new ReplyConversationCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.reply_recorded", "Reply recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(sent, message));
    }

    /// <summary>Moves a conversation to open, pending, resolved or closed.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The state.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conversation.</returns>
    [HttpPost("{id:guid}/status", Name = "communication.conversations.status")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConversationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ConversationStatusInput input, CancellationToken cancellationToken)
    {
        var conversation = await mediator.Send(new ChangeConversationStatusCommand(id, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(conversation, "communication.messages.conversation_status_changed", "Status changed.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}

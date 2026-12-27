// <copyright file="OmnichannelThreadsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.OmnichannelMessaging;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.OmnichannelMessaging;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Controllers;

/// <summary>The shared inbox.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="options">The deployment settings.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(OmnichannelRoutes.Root + "/threads")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OmnichannelThreadsController(ISender mediator, IOptions<OmnichannelOptions> options, ResourceMessages messages) : ControllerBase
{
    private const int MessagesPerPage = 100;

    /// <summary>Lists the conversations, newest activity first.</summary>
    /// <param name="filter">The query filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of conversations.</returns>
    [HttpGet(Name = "omnichannel.threads.index")]
    [ModuleAccess(OmnichannelRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OmniThreadDto>>>(StatusCodes.Status200OK)]
    public Task<IActionResult> List([FromQuery] OmniThreadListFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return ListAsync(filter, cancellationToken);
    }

    /// <summary>Shows a conversation.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conversation.</returns>
    [HttpGet("{id:guid}", Name = "omnichannel.threads.show")]
    [ModuleAccess(OmnichannelRoutes.Module)]
    [ProducesResponseType<ApiResponse<OmniThreadDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var thread = await mediator.Send(new GetOmniThreadQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.thread_loaded", "Conversation loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(thread, message));
    }

    /// <summary>Lists the messages, oldest first.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of messages.</returns>
    [HttpGet("{id:guid}/messages", Name = "omnichannel.threads.messages")]
    [ModuleAccess(OmnichannelRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OmniMessageDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Messages(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOmniThreadMessagesQuery(id, GridRequestReader.Read(Request.Query, MessagesPerPage)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("omnichannel.messages.thread_messages_listed", "Messages loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Sends a free-form reply.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the message and its delivery state.</returns>
    [HttpPost("{id:guid}/reply", Name = "omnichannel.threads.reply")]
    [ModuleAccess(OmnichannelRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OmniMessageDto>>(StatusCodes.Status201Created)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Reply(Guid id, [FromBody] OmniReplyBody body, CancellationToken cancellationToken)
    {
        var command = new ReplyOmniThreadCommand(id, body?.Body, OmnichannelRoutes.PublicBase(options.Value.PublicBaseUrl, Request));
        var sent = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = string.Equals(sent.DeliveryStatus, OmniDeliveryStatuses.Failed, StringComparison.Ordinal)
            ? await messages.TranslateAsync("omnichannel.messages.reply_failed", "The reply could not be sent.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("omnichannel.messages.reply_sent", "Reply sent.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(sent, message));
    }

    /// <summary>Assigns or releases a conversation.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The operator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conversation.</returns>
    [HttpPost("{id:guid}/assign", Name = "omnichannel.threads.assign")]
    [ModuleAccess(OmnichannelRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OmniThreadDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Assign(Guid id, [FromBody] OmniAssignInput input, CancellationToken cancellationToken)
    {
        var thread = await mediator.Send(new AssignOmniThreadCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.thread_assigned", "Conversation assigned.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(thread, message));
    }

    /// <summary>Changes the state of a conversation.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The state.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conversation.</returns>
    [HttpPost("{id:guid}/status", Name = "omnichannel.threads.status")]
    [ModuleAccess(OmnichannelRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OmniThreadDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] OmniThreadStatusBody body, CancellationToken cancellationToken)
    {
        var thread = await mediator.Send(new ChangeOmniThreadStatusCommand(id, body?.Status), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.thread_status_changed", "Conversation status changed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(thread, message));
    }

    /// <summary>Marks a conversation as read.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conversation.</returns>
    [HttpPost("{id:guid}/read", Name = "omnichannel.threads.read")]
    [ModuleAccess(OmnichannelRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OmniThreadDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> MarkRead(Guid id, CancellationToken cancellationToken)
    {
        var thread = await mediator.Send(new MarkOmniThreadReadCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.thread_read", "Conversation marked as read.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(thread, message));
    }

    /// <summary>Shows what may be sent to the customer.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The compliance state.</returns>
    [HttpGet("{id:guid}/compliance", Name = "omnichannel.threads.compliance")]
    [ModuleAccess(OmnichannelRoutes.Module)]
    [ProducesResponseType<ApiResponse<OmniComplianceDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Compliance(Guid id, CancellationToken cancellationToken)
    {
        var state = await mediator.Send(new GetOmniThreadComplianceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.thread_compliance_loaded", "Compliance status loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(state, message));
    }

    /// <summary>Lists the members a conversation can be assigned to.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members.</returns>
    [HttpGet("~/" + OmnichannelRoutes.Root + "/assignees", Name = "omnichannel.assignees")]
    [ModuleAccess(OmnichannelRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OmniOperatorDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Assignees(CancellationToken cancellationToken)
    {
        var operators = await mediator.Send(new ListOmniAssigneesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.assignees_listed", "Operators loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(operators, message));
    }

    private async Task<IActionResult> ListAsync(OmniThreadListFilter filter, CancellationToken cancellationToken)
    {
        var query = new ListOmniThreadsQuery(GridRequestReader.Read(Request.Query))
        {
            Status = filter.Status,
            ChannelType = filter.ChannelType,
            Assigned = filter.Assigned,
            LinkedEntityType = filter.LinkedEntityType,
            LinkedEntityId = filter.LinkedEntityId,
            ContactId = filter.ContactId,
            Search = filter.Search,
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("omnichannel.messages.threads_listed", "Conversations loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}

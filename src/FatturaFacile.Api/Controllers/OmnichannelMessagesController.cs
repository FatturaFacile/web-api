// <copyright file="OmnichannelMessagesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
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

/// <summary>Template sending, the messaging panel of a record and delivery analytics.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="options">The deployment settings.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(OmnichannelRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OmnichannelMessagesController(ISender mediator, IOptions<OmnichannelOptions> options, ResourceMessages messages) : ControllerBase
{
    /// <summary>Sends an approved template about a record.</summary>
    /// <param name="input">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The message with its delivery state.</returns>
    [HttpPost("messages/dispatch", Name = "omnichannel.messages.dispatch")]
    [ModuleAccess(OmnichannelRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OmniMessageDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Dispatch([FromBody] DispatchOmniMessageInput input, CancellationToken cancellationToken)
    {
        var command = new DispatchOmniMessageCommand(input, OmnichannelRoutes.PublicBase(options.Value.PublicBaseUrl, Request));
        var sent = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var failed = string.Equals(sent.DeliveryStatus, OmniDeliveryStatuses.Failed, StringComparison.Ordinal)
            || string.Equals(sent.DeliveryStatus, OmniDeliveryStatuses.FallbackTriggered, StringComparison.Ordinal);
        var message = failed
            ? await messages.TranslateAsync("omnichannel.messages.dispatch_failed", "The message could not be sent.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("omnichannel.messages.dispatched", "Message sent.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(sent, message));
    }

    /// <summary>Gets the conversation, messages and sendable templates of a record.</summary>
    /// <param name="entityType">invoice, quote, appointment, support_ticket, sales_order or contact.</param>
    /// <param name="entityId">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The context.</returns>
    [HttpGet("entities/{entityType}/{entityId:guid}/context", Name = "omnichannel.entities.context")]
    [ModuleAccess(OmnichannelRoutes.Module)]
    [ProducesResponseType<ApiResponse<OmniEntityContextDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Context(string entityType, Guid entityId, CancellationToken cancellationToken)
    {
        var context = await mediator.Send(new GetOmniEntityContextQuery(entityType, entityId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.context_loaded", "Messaging context loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(context, message));
    }

    /// <summary>Gets delivery analytics.</summary>
    /// <param name="from">The first day (yyyy-MM-dd).</param>
    /// <param name="to">The last day (yyyy-MM-dd).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The analytics.</returns>
    [HttpGet("analytics", Name = "omnichannel.analytics")]
    [ModuleAccess(OmnichannelRoutes.Module)]
    [ProducesResponseType<ApiResponse<OmniAnalyticsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Analytics([FromQuery] string? from, [FromQuery] string? to, CancellationToken cancellationToken)
    {
        var analytics = await mediator.Send(new GetOmniAnalyticsQuery(from, to), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.analytics_loaded", "Analytics loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(analytics, message));
    }
}

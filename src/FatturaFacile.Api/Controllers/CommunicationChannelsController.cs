// <copyright file="CommunicationChannelsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Communication;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The channel settings of the company.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CommunicationRoutes.Root + "/channels")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CommunicationChannelsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the configured channels without their secrets.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The channels.</returns>
    [HttpGet(Name = "communication.channels.index")]
    [ModuleAccess(CommunicationRoutes.ChannelsModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CommunicationChannelDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var channels = await mediator.Send(new ListChannelsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.channels_listed", "Channels loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(channels, message));
    }

    /// <summary>Configures a channel.</summary>
    /// <param name="channel">email, whatsapp, telegram or sms.</param>
    /// <param name="input">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The channel.</returns>
    [HttpPut("{channel}", Name = "communication.channels.update")]
    [ModuleAccess(CommunicationRoutes.ChannelsModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CommunicationChannelDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(string channel, [FromBody] ChannelInput input, CancellationToken cancellationToken)
    {
        var saved = await mediator.Send(new SaveChannelCommand(channel, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.channel_saved", "Channel saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(saved, message));
    }

    /// <summary>Sends a short test message through a channel.</summary>
    /// <param name="channel">email, whatsapp, telegram or sms.</param>
    /// <param name="body">The recipient.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the logged attempt, or 502 when the provider failed.</returns>
    [HttpPost("{channel}/test", Name = "communication.channels.test")]
    [ModuleAccess(CommunicationRoutes.ChannelsModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeliveryLogDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<DeliveryLogDto>>(StatusCodes.Status502BadGateway)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Test(string channel, [FromBody] ChannelTestBody body, CancellationToken cancellationToken)
    {
        var log = await mediator.Send(new TestChannelCommand(channel, body?.Recipient), cancellationToken).ConfigureAwait(false);
        return await DeliveryResponses.CreateAsync(log, messages, cancellationToken).ConfigureAwait(false);
    }
}

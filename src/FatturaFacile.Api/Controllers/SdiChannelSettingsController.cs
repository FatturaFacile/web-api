// <copyright file="SdiChannelSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sdi;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sdi.Channels;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The SDI channel of a company (Laravel "SdiChannelController", module "system", owners and administrators).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/sdi-channel")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SdiChannelSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "system";

    /// <summary>
    /// Shows the channel, without its secrets.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the channel.</returns>
    [HttpGet("", Name = "sdi.channel.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SdiChannelDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var channel = await mediator.Send(new GetSdiChannelQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.channel_retrieved", "SDI channel retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(WithWebhookUrl(channel), message));
    }

    /// <summary>
    /// Chooses the channel and stores its credentials. Values left out keep what is stored.
    /// </summary>
    /// <param name="body">The settings.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the updated channel.</returns>
    [HttpPut("", Name = "sdi.channel.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SdiChannelDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<UpdateSdiChannelCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SdiChannelPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var channel = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.channel_updated", "SDI channel updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(WithWebhookUrl(channel), message));
    }

    /// <summary>
    /// Reads the channel now, without waiting for a scheduler.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>202.</returns>
    [HttpPost("poll", Name = "sdi.channel.poll")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Poll(CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new PollSdiChannelCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.poll_queued", "SDI channel read queued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Lists the latest inbound messages kept aside.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the messages.</returns>
    [HttpGet("quarantine", Name = "sdi.channel.quarantine")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SdiInboundLogDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Quarantine(CancellationToken cancellationToken)
    {
        var logs = await mediator.Send(new ListSdiQuarantineQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.quarantine", "Inbound SDI messages in quarantine retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(logs, message));
    }

    /// <summary>
    /// Reads a quarantined message again.
    /// </summary>
    /// <param name="log">The inbound log.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the message; 422 while no channel can read it again.</returns>
    [HttpPost("quarantine/{log:guid}/retry", Name = "sdi.channel.quarantine.retry")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SdiInboundLogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Retry(Guid log, CancellationToken cancellationToken)
    {
        var entry = await mediator.Send(new RetrySdiQuarantineCommand(log), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.quarantine_retried", "Quarantined SDI message read again", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(entry, message));
    }

    private SdiChannelDto WithWebhookUrl(SdiChannelDto channel) =>
        channel.WebhookPath is null ? channel : channel with { WebhookUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}{channel.WebhookPath}" };
}

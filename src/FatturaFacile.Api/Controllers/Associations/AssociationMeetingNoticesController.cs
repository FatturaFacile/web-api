// <copyright file="AssociationMeetingNoticesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The notice, the participants and the quorum of the meetings.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/meetings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationMeetingNoticesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Sends the notice of a meeting.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="payload">Channel and recipients.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/notices", Name = "associations.meetings.notices")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MeetingDeliveryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Notices(Guid id, [FromBody] SendMeetingNoticePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return NoticesCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Calls people from the registry to a meeting.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="payload">Who to call.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/participants", Name = "associations.meetings.participants.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AddMeetingParticipantsResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ParticipantsStore(Guid id, [FromBody] AddParticipantsPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return ParticipantsStoreCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Records a proxy.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="payload">Who gives and who receives it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/proxies", Name = "associations.meetings.proxies")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MeetingParticipantDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Proxies(Guid id, [FromBody] GrantProxyPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return ProxiesCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Computes the quorum of a call.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="call">First or second.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}/quorum", Name = "associations.meetings.quorum")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MeetingQuorumDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Quorum(Guid id, [FromQuery] string? call, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMeetingQuorumQuery(id, call), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.quorum_loaded", "Quorum computed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> NoticesCoreAsync(Guid id, SendMeetingNoticePayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SendMeetingNoticeCommand(id, payload.Channel, payload.Mode, payload.MemberIds), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.notice_sent", "Notice sent", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> ParticipantsStoreCoreAsync(Guid id, AddParticipantsPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AddMeetingParticipantsCommand(id, payload.Source, payload.MemberIds, payload.RegistryTypeId, payload.SocialRoleIds, payload.Eligible), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.participants_added", "Participants added", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> ProxiesCoreAsync(Guid id, GrantProxyPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GrantMeetingProxyCommand(id, payload.GrantorParticipantId, payload.HolderParticipantId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.proxy_granted", "Proxy recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

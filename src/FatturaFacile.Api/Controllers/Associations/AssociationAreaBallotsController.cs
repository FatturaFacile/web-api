// <copyright file="AssociationAreaBallotsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Associations.Ballots;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>
/// Member-area ballot listing and online voting endpoints.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/association-area/ballots")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class AssociationAreaBallotsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists open ballots the caller can vote on, including proxy votes.
    /// </summary>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list of open ballots.</returns>
    [HttpGet("", Name = "associations.area.ballots.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AreaBallotDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Index(
        [FromHeader(Name = "X-Area-Token")] string? areaToken,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListAreaBallotsQuery(areaToken), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.ballots_loaded", "Ballots retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Casts an online vote in an open ballot for oneself or a represented participant.
    /// </summary>
    /// <param name="id">The ballot identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="payload">The vote payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Confirmation that the vote was recorded.</returns>
    [HttpPost("{id:guid}/vote", Name = "associations.area.ballots.vote")]
    [NeverStoreRequest]
    [ProducesResponseType<ApiResponse<CastAreaVoteResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> Vote(
        Guid id,
        [FromHeader(Name = "X-Area-Token")] string? areaToken,
        [FromBody] CastAssociationVotePayload payload,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return VoteCoreAsync(id, areaToken, payload, cancellationToken);
    }

    private async Task<IActionResult> VoteCoreAsync(
        Guid id,
        string? areaToken,
        CastAssociationVotePayload payload,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CastAreaVoteCommand(areaToken, id, payload.Choice, payload.OnBehalfOf, payload.ParticipantId),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.vote_recorded", "Vote recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}

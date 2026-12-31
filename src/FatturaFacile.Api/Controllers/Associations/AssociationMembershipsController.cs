// <copyright file="AssociationMembershipsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Memberships;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The memberships of the people.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/memberships")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationMembershipsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists the memberships.</summary>
    /// <param name="yearId">Only this year.</param>
    /// <param name="status">Only this status.</param>
    /// <param name="memberId">Only this person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of memberships.</returns>
    [HttpGet(Name = "associations.memberships.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MembershipDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "year_id")] Guid? yearId, [FromQuery] string? status, [FromQuery(Name = "member_id")] Guid? memberId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMembershipsQuery(GridRequestReader.Read(Request.Query), yearId, status, memberId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.memberships_loaded", "Memberships retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Opens a membership for a person.</summary>
    /// <param name="payload">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost(Name = "associations.memberships.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MembershipDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] MembershipFields payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateMembershipCommand(payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.membership_created", "Membership opened", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Shows a membership.</summary>
    /// <param name="id">The membership.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}", Name = "associations.memberships.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MembershipDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMembershipQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.membership_loaded", "Membership retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Activates a membership: card number, QR, registry type and fee.</summary>
    /// <param name="id">The membership.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/activate", Name = "associations.memberships.activate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MembershipDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ActivateMembershipCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.membership_activated", "Membership activated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the digital card of a membership.</summary>
    /// <param name="id">The membership.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/card", Name = "associations.memberships.card")]
    [ModuleAccess(Module)]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Card(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DownloadMembershipCardQuery(id), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), "application/pdf", result.FileName);
    }

    /// <summary>Ends a membership; its credentials stop working.</summary>
    /// <param name="id">The membership.</param>
    /// <param name="payload">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/cease", Name = "associations.memberships.cease")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MembershipDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cease(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] MembershipReasonPayload? payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new EndMembershipCommand(id, Cease: true, payload?.Reason), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.membership_ceased", "Membership ended", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Renews a membership in a following year.</summary>
    /// <param name="id">The membership.</param>
    /// <param name="payload">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/renew", Name = "associations.memberships.renew")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MembershipDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Renew(Guid id, [FromBody] MembershipRenewalFields payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RenewMembershipCommand(id, payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.membership_renewed", "Membership renewed", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Suspends a membership; its credentials stop working.</summary>
    /// <param name="id">The membership.</param>
    /// <param name="payload">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/suspend", Name = "associations.memberships.suspend")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MembershipDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Suspend(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] MembershipReasonPayload? payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new EndMembershipCommand(id, Cease: false, payload?.Reason), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.membership_suspended", "Membership suspended", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

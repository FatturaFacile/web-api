// <copyright file="SiemSessionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Siem;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Siem;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Active sessions: the own devices of a member and every session of the tenant.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SiemRoutes.Security)]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class SiemSessionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the own sessions, flagging the current one.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("me/sessions", Name = "siem.me.sessions.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SiemSessionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Mine(CancellationToken cancellationToken)
    {
        var page = await mediator.Send(SiemQueries.Sessions(Request.Query, mineOnly: true), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(page, await TextAsync("listed", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Ends one of the own sessions.</summary>
    /// <param name="id">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("me/sessions/{id:guid}", Name = "siem.me.sessions.revoke")]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    [ProducesResponseType<ApiResponse<SiemSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RevokeMine(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RevokeSiemSessionCommand(id, AsAdministrator: false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("session_revoked", "The session was ended.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Ends any session of the tenant.</summary>
    /// <param name="id">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("sessions/{id:guid}", Name = "siem.sessions.revoke")]
    [ModuleAccess(SiemRoutes.Module, ModuleAccessLevel.Write)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    [ProducesResponseType<ApiResponse<SiemSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Revoke(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RevokeSiemSessionCommand(id, AsAdministrator: true), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("session_revoked", "The session was ended.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Disconnects all the own devices.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("me/sessions/revoke-all", Name = "siem.me.sessions.revoke-all")]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    [ProducesResponseType<ApiResponse<RevokedSessionsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RevokeAllMine([FromBody] RevokeAllBody? body, CancellationToken cancellationToken)
    {
        var revoked = await mediator.Send(new RevokeAllSiemSessionsCommand(MineOnly: true, UserId: null, body?.ExceptCurrent), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(new RevokedSessionsDto(revoked), await TextAsync("sessions_revoked", "The sessions were ended.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Disconnects every device of the tenant, or of one user.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("sessions/revoke-all", Name = "siem.sessions.revoke-all")]
    [ModuleAccess(SiemRoutes.Module, ModuleAccessLevel.Write)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    [ProducesResponseType<ApiResponse<RevokedSessionsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RevokeAll([FromBody] RevokeAllBody? body, CancellationToken cancellationToken)
    {
        var revoked = await mediator.Send(new RevokeAllSiemSessionsCommand(MineOnly: false, body?.UserId, body?.ExceptCurrent), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(new RevokedSessionsDto(revoked), await TextAsync("sessions_revoked", "The sessions were ended.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Lists the sessions of the tenant.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("sessions", Name = "siem.sessions.index")]
    [ModuleAccess(SiemRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SiemSessionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var page = await mediator.Send(SiemQueries.Sessions(Request.Query, mineOnly: false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(page, await TextAsync("listed", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("siem_access_logs.messages." + key, fallback, cancellationToken);
}

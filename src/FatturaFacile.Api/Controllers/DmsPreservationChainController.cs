// <copyright file="DmsPreservationChainController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The preservation chain that anchors the closed preservation packages of a company.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/dms/preservation-chain")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DmsPreservationChainController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "documents";

    /// <summary>Lists the links of the chain in order.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "dms.preservation-chain.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DmsPreservationLinkDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPreservationChainQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.chain_listed", "Preservation chain loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Anchors the closed preservation packages that are not in the chain yet, oldest first (owners and administrators), and returns the new links.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("anchor", Name = "dms.preservation-chain.anchor")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DmsPreservationLinkDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Anchor(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AnchorPreservationChainCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.chain_anchored", "Preservation chain anchored.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets the state of the chain: its length, its last link, the closed packages that wait and whether every link checks out.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("status", Name = "dms.preservation-chain.status")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DmsPreservationStatusDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Status(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPreservationStatusQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.chain_status_loaded", "Preservation chain state loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Checks every link of the chain, from the first, against its hashes and, when the package is known, against the package itself.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("verify", Name = "dms.preservation-chain.verify")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DmsPreservationVerificationDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Verify(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VerifyPreservationChainQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.chain_verified", "Preservation chain checked.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

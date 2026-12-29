// <copyright file="AssociationNetworkController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Network;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>Affiliation to a parent body, governed by the consent of the affiliate.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/network")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationNetworkController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>As a parent body, asks a company to affiliate.</summary>
    /// <param name="payload">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("affiliates", Name = "associations.network.affiliates")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AffiliationRequestDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> RequestAffiliation([FromBody] RequestAffiliationPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return RequestAffiliationCoreAsync(payload, cancellationToken);
    }

    /// <summary>Shows the affiliation code of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("code", Name = "associations.network.code")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<AffiliationCodeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Code(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAffiliationCodeQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.affiliation_code_loaded", "Affiliation code retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the parent bodies and the consents given.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("consents", Name = "associations.network.consents.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NetworkLinkDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Consents(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListNetworkConsentsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.consents_loaded", "Consents retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Consents to share aggregated figures.</summary>
    /// <param name="id">The affiliation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("consents/{id:guid}/grant", Name = "associations.network.consents.grant")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NetworkLinkDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Grant(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DecideNetworkConsentCommand(id, Grant: true), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.consent_granted", "Consent granted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Withdraws the consent.</summary>
    /// <param name="id">The affiliation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("consents/{id:guid}/withdraw", Name = "associations.network.consents.withdraw")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NetworkLinkDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Withdraw(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DecideNetworkConsentCommand(id, Grant: false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.consent_withdrawn", "Consent withdrawn", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>As a parent body, reads the figures of the affiliates that gave consent.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("figures", Name = "associations.network.figures")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<NetworkFiguresDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Figures(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNetworkFiguresQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.network_figures_loaded", "Figures retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> RequestAffiliationCoreAsync(RequestAffiliationPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RequestAffiliationCommand(payload.AffiliationCode), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.affiliation_requested", "Affiliation requested", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}

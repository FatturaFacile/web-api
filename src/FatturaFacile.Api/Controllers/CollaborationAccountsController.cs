// <copyright file="CollaborationAccountsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CollaborationWorkspace;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The collaboration status of a member, the OAuth2 consents and the personal account links.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CollaborationWorkspaceRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CollaborationAccountsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the workspaces of the company, the platforms available and the accounts and calendars of the member.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status.</returns>
    [HttpGet("status", Name = "collaboration.workspace.status")]
    [ModuleAccess(CollaborationWorkspaceRoutes.PersonalModule)]
    [ProducesResponseType<ApiResponse<WorkspaceStatusDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Status(CancellationToken cancellationToken)
    {
        var status = await mediator.Send(new GetWorkspaceStatusQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration_workspace.messages.status_loaded", "Status loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(status, message));
    }

    /// <summary>Starts a consent: purpose "workspace" (administrators, default) or "identity".</summary>
    /// <param name="platform">teams, slack or google.</param>
    /// <param name="input">The purpose.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The address of the provider and the state.</returns>
    [HttpPost("oauth/{platform}/authorize-url", Name = "collaboration.workspace.oauth.authorize-url")]
    [ModuleAccess(CollaborationWorkspaceRoutes.PersonalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OAuthAuthorizeUrlDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> AuthorizeUrl(string platform, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] WorkspaceOAuthInput? input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new BuildOAuthAuthorizeUrlCommand(platform, input?.Purpose), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration_workspace.messages.authorize_url_built", "Authorisation started.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Finishes a consent: connects the workspace or links the personal account. The state is valid once.</summary>
    /// <param name="platform">teams, slack or google.</param>
    /// <param name="input">The code, state and purpose.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The workspace or the account.</returns>
    [HttpPost("oauth/{platform}/callback", Name = "collaboration.workspace.oauth.callback")]
    [ModuleAccess(CollaborationWorkspaceRoutes.PersonalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OAuthCompletionDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Callback(string platform, [FromBody] WorkspaceOAuthInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CompleteOAuthCommand(platform, input), cancellationToken).ConfigureAwait(false);
        var message = result.Integration is null
            ? await messages.TranslateAsync("collaboration_workspace.messages.identity_linked", "Account linked.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("collaboration_workspace.messages.workspace_connected", "Workspace connected.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Links the personal account of the member.</summary>
    /// <param name="input">The platform, code and state.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account.</returns>
    [HttpPost("identity/link", Name = "collaboration.workspace.identity.link")]
    [ModuleAccess(CollaborationWorkspaceRoutes.PersonalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkspaceIdentityDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Link([FromBody] LinkIdentityInput input, CancellationToken cancellationToken)
    {
        var identity = await mediator.Send(new LinkIdentityCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration_workspace.messages.identity_linked", "Account linked.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(identity, message));
    }

    /// <summary>Removes the personal link with its tokens and calendars.</summary>
    /// <param name="platform">teams, slack or google.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("identity/unlink/{platform}", Name = "collaboration.workspace.identity.unlink")]
    [ModuleAccess(CollaborationWorkspaceRoutes.PersonalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Unlink(string platform, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new UnlinkIdentityCommand(platform), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}

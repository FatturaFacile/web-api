// <copyright file="GovernanceMembersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Governance;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Governance;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The members of the company for the owner pickers.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GovernanceRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GovernanceMembersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the active members of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members by name.</returns>
    [HttpGet("members", Name = "governance.members")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GovMemberDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Members(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListGovMembersQuery(), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.members_listed", "Members loaded.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}

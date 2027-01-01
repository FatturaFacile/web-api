// <copyright file="AccessOverviewController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Settings.Members;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The choices of the member form and the limits of the plan.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AccessOverviewController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "system";

    /// <summary>Lists the roles, modules and levels a membership can use.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The choices.</returns>
    [HttpGet("access-options", Name = "settings.access-options")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MemberAccessOptionsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Options(CancellationToken cancellationToken)
    {
        var options = await mediator.Send(new GetMemberAccessOptionsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("settings.members.options", "Access options retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(options, message));
    }

    /// <summary>Reads the plan of the company and how much of it is used.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    [HttpGet("access/limits", Name = "settings.access.limits")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TenantPlanDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Limits(CancellationToken cancellationToken)
    {
        var plan = await mediator.Send(new GetAccessLimitsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("settings.members.limits", "Access limits retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(plan, message));
    }
}

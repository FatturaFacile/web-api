// <copyright file="TenantUsersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Settings.TenantUsers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The members of the active tenant (Laravel "SettingsController@users").
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/users")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class TenantUsersController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Lists the members, suspended ones included, ordered by name.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members.</returns>
    [HttpGet(Name = "settings.users")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TenantMemberDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var members = await mediator.Send(new ListTenantUsersQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(members, "Tenant users retrieved"));
    }
}

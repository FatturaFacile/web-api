// <copyright file="MobileTenantsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Tenants;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The company switcher of the app.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/mobile/tenants")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MobileTenantsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the companies the signed-in user belongs to, by name, with the role and the module levels of each membership.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The companies of the user.</returns>
    [HttpGet("", Name = "mobile.tenants.index")]
    [ModuleAccess(MobileModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<UserTenantAccessDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var tenants = await mediator.Send(new ListMobileTenantsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.tenants_retrieved", "Tenants retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(tenants, message));
    }
}

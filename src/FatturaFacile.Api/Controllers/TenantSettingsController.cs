// <copyright file="TenantSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Settings;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Settings.TenantSettings;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Organization settings of the active tenant (Laravel "SettingsController@tenant" and "@updateTenant").
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/tenant")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class TenantSettingsController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// The module guarding the update.
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// Gets the settings of the active tenant; any member can read them.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tenant settings.</returns>
    [HttpGet(Name = "settings.tenant")]
    [ProducesResponseType<ApiResponse<TenantSettingsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var tenant = await mediator.Send(new GetTenantSettingsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(tenant, "Tenant settings retrieved"));
    }

    /// <summary>
    /// Updates the supplied fields of the active tenant. The free-form "settings" are merged, never replaced.
    /// </summary>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated tenant settings.</returns>
    [HttpPut(Name = "settings.tenant.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TenantSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(
        [FromBody] JsonElement body,
        [FromServices] IValidator<UpdateTenantSettingsCommand> validator,
        CancellationToken cancellationToken)
    {
        var payload = TenantSettingsPayload.Parse(body);
        var command = await payload.EnsureTypesAsync(payload.ToCommand(), validator, cancellationToken).ConfigureAwait(false);
        var tenant = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(tenant, "Tenant settings updated successfully"));
    }
}

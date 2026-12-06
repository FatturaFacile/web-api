// <copyright file="PortalSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Crm;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Portal;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Customer portal settings of the active tenant (Laravel "PortalSettingController", module "crm").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm/portal-settings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PortalSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = ContactsController.Module;

    /// <summary>
    /// Gets the portal settings (the defaults when nothing was saved yet).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The portal settings.</returns>
    [HttpGet(Name = "crm.portal-settings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PortalSettingDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var settings = await mediator.Send(new GetPortalSettingQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("crm.messages.portal_retrieved", "Portal settings retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }

    /// <summary>
    /// Creates or updates the supplied portal settings.
    /// </summary>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved portal settings.</returns>
    [HttpPut(Name = "crm.portal-settings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PortalSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<SavePortalSettingCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PortalSettingPayload.Parse(body);
        var settings = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("crm.messages.portal_saved", "Portal settings saved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }
}

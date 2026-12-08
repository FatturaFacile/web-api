// <copyright file="SdiConfigurationSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sdi;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sdi.Setup;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The transmission and signature settings (Laravel "SdiConfigurationController", module "system").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/sdi")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SdiConfigurationSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "system";

    /// <summary>
    /// Shows the settings; credentials and certificate are only reported as present or not.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the settings.</returns>
    [HttpGet("", Name = "sdi.configuration.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SdiConfigurationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var settings = await mediator.Send(new GetSdiConfigurationQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.settings_retrieved", "SDI settings retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }

    /// <summary>
    /// Saves the settings from a JSON body, or from a multipart form carrying a "certificate" file and its
    /// "certificate_password".
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the saved settings.</returns>
    [HttpPut("", Name = "sdi.configuration.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("application/json", "multipart/form-data")]
    [ProducesResponseType<ApiResponse<SdiConfigurationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromServices] IValidator<UpdateSdiConfigurationCommand> validator, CancellationToken cancellationToken)
    {
        var payload = await SdiConfigurationPayload.ReadAsync(Request, cancellationToken).ConfigureAwait(false);
        var command = await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var settings = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.settings_saved", "SDI settings saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }
}

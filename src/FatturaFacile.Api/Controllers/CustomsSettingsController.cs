// <copyright file="CustomsSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Customs;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Customs;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The customs setup of the company (Laravel "CustomsSettingsController", module "customs").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/customs/settings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomsSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module key.</summary>
    public const string Module = "customs";

    /// <summary>Shows the customs settings, with the defaults while nothing was saved.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "customs.settings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsSettingsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomsSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.settings_loaded", "Customs settings retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates or changes the customs settings; a field that is not sent keeps its value.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("", Name = "customs.settings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<SaveCustomsSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsPayload.SettingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.settings_saved", "Customs settings saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

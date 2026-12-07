// <copyright file="SwissVatConfigController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SwissVat;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The Swiss VAT configuration of the tenant (Laravel "SwissVatConfigController", module "swiss_vat"): the reads need the read
/// level of the module, the save the write level. Send an "Idempotency-Key" header to make retries of the save safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SwissVatModule.Route + "/config")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SwissVatConfigController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Shows the configuration; a tenant that never saved one sees the defaults.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration.</returns>
    [HttpGet("", Name = "swiss-vat.config.show")]
    [ModuleAccess(SwissVatModule.Code)]
    [ProducesResponseType<ApiResponse<SwissVatSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var config = await mediator.Send(new GetSwissVatConfigQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(config));
    }

    /// <summary>
    /// Saves the configuration (creating it on the first save).
    /// </summary>
    /// <param name="body">The "accounting_method", "consideration_basis" and "reporting_frequency" and the optional settings.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration.</returns>
    [HttpPut("", Name = "swiss-vat.config.update")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SwissVatSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<SaveSwissVatConfigCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SwissVatConfigPayload.Parse(body).ToCommandAsync(validator, cancellationToken).ConfigureAwait(false);
        var config = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_vat.messages.config_saved", "Swiss VAT configuration saved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(config, message));
    }
}

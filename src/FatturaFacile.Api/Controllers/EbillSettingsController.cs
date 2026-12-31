// <copyright file="EbillSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SwissEbill;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SwissEbill.Settings;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The Swiss eBill settings of a company, which are those of its default issuer (Laravel "EbillSettingsController",
/// module "swiss_ebill").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/swiss-ebill/settings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EbillSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "swiss_ebill";

    /// <summary>
    /// Shows the default issuer without its secrets, creating it on first use.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the settings.</returns>
    [HttpGet("", Name = "swiss-ebill.settings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<EbillSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var setting = await mediator.Send(new GetEbillSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(setting.WithWebhookUrl(Request), message));
    }

    /// <summary>
    /// Saves the default issuer.
    /// </summary>
    /// <param name="body">The settings.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the saved settings.</returns>
    [HttpPut("", Name = "swiss-ebill.settings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<SaveEbillSettingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EbillSettingPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var setting = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.saved", "The Swiss eBill settings were saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(setting.WithWebhookUrl(Request), message));
    }

    /// <summary>
    /// Verifies the credentials of the default issuer against its gateway.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the outcome; 422 while nothing is configured.</returns>
    [HttpPost("test-connection", Name = "swiss-ebill.settings.test-connection")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillConnectionTestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TestConnection(CancellationToken cancellationToken)
    {
        var test = await mediator.Send(new TestEbillConnectionCommand(), cancellationToken).ConfigureAwait(false);
        var connected = test.Result.IsConnected();
        var message = await messages.TranslateAsync(
            connected ? "swiss_ebill.messages.connection_ok" : "swiss_ebill.messages.connection_failed",
            connected ? "The eBill gateway is reachable and accepted the credentials." : "The eBill gateway test failed.",
            cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(test with { Settings = test.Settings.WithWebhookUrl(Request) }, message));
    }

    /// <summary>
    /// Issues a new webhook secret for the default issuer, returned once.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the settings and the new secret.</returns>
    [HttpPost("rotate-webhook-secret", Name = "swiss-ebill.settings.rotate-webhook-secret")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [RedactStoredResponse("webhook_secret")]
    [ProducesResponseType<ApiResponse<EbillSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RotateWebhookSecret(CancellationToken cancellationToken)
    {
        var setting = await mediator.Send(new RotateEbillWebhookSecretCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.secret_rotated", "A new webhook secret was issued. Copy it now: it is not shown again.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(setting.WithWebhookUrl(Request), message));
    }
}

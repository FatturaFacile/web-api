// <copyright file="ArubaConfigurationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.ArubaEInvoicing;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The connection of a company to Aruba (module "system"). Saving it is for owners and administrators; the password, the tokens and the webhook secret are never returned, except the new webhook secret in the answer that creates it.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/aruba")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ArubaConfigurationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "system";

    /// <summary>Shows the configuration; a company without one gets the defaults.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "aruba.configuration.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ArubaConfigurationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetArubaConfigurationQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.configuration_shown", "Aruba configuration retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(WithWebhookUrl(result), message));
    }

    /// <summary>Saves the configuration. A value left out (or null) keeps the stored one; the first save generates the webhook secret and returns it once.</summary>
    /// <param name="body">The settings.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("", Name = "aruba.configuration.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ArubaConfigurationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<UpdateArubaConfigurationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ArubaPayload.ConfigurationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.configuration_saved", "Aruba configuration saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(WithWebhookUrl(result), message));
    }

    /// <summary>Signs in to Aruba with the stored credentials. Aruba refusing them is a 200 with ok = false.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("test-connection", Name = "aruba.configuration.test")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ArubaConnectionTestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TestConnection(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TestArubaConnectionCommand(), cancellationToken).ConfigureAwait(false);
        var key = result.Ok ? "aruba.message.connection_ok" : "aruba.message.connection_failed";
        var message = await messages.TranslateAsync(key, result.Ok ? "Connection to Aruba works." : "Connection to Aruba failed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result with { Configuration = WithWebhookUrl(result.Configuration) }, message));
    }

    /// <summary>Generates a new webhook secret; the old one stops working and the new one is returned this once.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("webhook-secret/rotate", Name = "aruba.configuration.rotate-secret")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [RedactStoredResponse("webhook_secret")]
    [ProducesResponseType<ApiResponse<ArubaConfigurationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RotateWebhookSecret(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RotateArubaWebhookSecretCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.webhook_secret_rotated", "Webhook secret rotated. Copy it now: it is not shown again.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(WithWebhookUrl(result), message));
    }

    private ArubaConfigurationDto WithWebhookUrl(ArubaConfigurationDto configuration) =>
        configuration with { WebhookUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}/api/v1/webhooks/aruba/" };
}

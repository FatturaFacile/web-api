// <copyright file="OpenApiInvoiceSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.OpenApiInvoice;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The connection of a company to OpenAPI.com Invoice and the reference data of the screens.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(OaiRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OpenApiInvoiceSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the reference data.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data.</returns>
    [HttpGet("meta", Name = "openapi-invoice.meta")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<OaiMetaDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Meta(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOaiMetaQuery(), cancellationToken).ConfigureAwait(false), await LoadedAsync(cancellationToken).ConfigureAwait(false)));

    /// <summary>Gets the counters of invoices, receipts, callbacks and calls.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counters.</returns>
    [HttpGet("dashboard", Name = "openapi-invoice.dashboard")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<OaiDashboardDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOaiDashboardQuery(), cancellationToken).ConfigureAwait(false), await LoadedAsync(cancellationToken).ConfigureAwait(false)));

    /// <summary>Shows the settings without the token, creating the defaults on first use.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet("settings", Name = "openapi-invoice.settings.show")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<OaiSettingDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var settings = await mediator.Send(new GetOaiSettingsQuery(OaiRoutes.RequestAddress(Request)), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Saves the environment, token and enabled countries.</summary>
    /// <param name="body">The settings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved settings.</returns>
    [HttpPut("settings", Name = "openapi-invoice.settings.update")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update([FromBody] OaiSettingsBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return SaveAsync(body, cancellationToken);
    }

    /// <summary>Tests reachability and authentication per enabled country.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("settings/test-connection", Name = "openapi-invoice.settings.test-connection")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiConnectionTestDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> TestConnection(CancellationToken cancellationToken)
    {
        var test = await mediator.Send(new TestOaiConnectionCommand(OaiRoutes.RequestAddress(Request)), cancellationToken).ConfigureAwait(false);
        var connected = string.Equals(test.Result.Status, "connected", StringComparison.Ordinal);
        var message = await messages.TranslateAsync(
            connected ? "openapi_invoice.messages.connection_ok" : "openapi_invoice.messages.connection_failed",
            connected ? "The connection works." : "The connection test failed.",
            cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(test, message));
    }

    /// <summary>Issues a new webhook secret, returned once.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings with the secret.</returns>
    [HttpPost("settings/rotate-webhook-secret", Name = "openapi-invoice.settings.rotate-webhook-secret")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [RedactStoredResponse("webhook_secret")]
    [ProducesResponseType<ApiResponse<OaiSettingDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RotateWebhookSecret(CancellationToken cancellationToken)
    {
        var settings = await mediator.Send(new RotateOaiWebhookSecretCommand(OaiRoutes.RequestAddress(Request)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.secret_rotated", "A new webhook secret was issued.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }

    private Task<string> LoadedAsync(CancellationToken cancellationToken) =>
        messages.TranslateAsync("openapi_invoice.messages.loaded", "Loaded.", cancellationToken);

    private async Task<IActionResult> SaveAsync(OaiSettingsBody body, CancellationToken cancellationToken)
    {
        var command = new SaveOaiSettingsCommand
        {
            IsEnabled = body.IsEnabled,
            Environment = body.Environment,
            ApiToken = body.ApiToken,
            TimeoutSeconds = body.TimeoutSeconds,
            AutoSyncInvoices = body.AutoSyncInvoices,
            EnabledCountries = body.EnabledCountries,
            RequestBaseUrl = OaiRoutes.RequestAddress(Request),
        };
        var settings = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }
}

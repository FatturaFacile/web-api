// <copyright file="EbillIssuersController.cs" company="Fattura Facile">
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
/// The eBill issuers (billers) of a company, each with its own Biller ID, provider, credentials and webhook (Laravel
/// "EbillIssuerController", module "swiss_ebill").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/swiss-ebill/issuers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EbillIssuersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "swiss_ebill";

    /// <summary>
    /// Lists the issuers, the default one first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the issuers.</returns>
    [HttpGet("", Name = "swiss-ebill.issuers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EbillSettingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var issuers = await mediator.Send(new ListEbillIssuersQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.listed", "Records retrieved successfully.", cancellationToken).ConfigureAwait(false);
        IReadOnlyList<EbillSettingDto> data = [.. issuers.Select(i => i.WithWebhookUrl(Request))];
        return Ok(ApiResponse.Success(data, message));
    }

    /// <summary>
    /// Adds an issuer. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The settings.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the issuer.</returns>
    [HttpPost("", Name = "swiss-ebill.issuers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillSettingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveEbillSettingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EbillSettingPayload.Parse(body, newIssuer: true).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var issuer = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.issuer_created", "The eBill issuer was added.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(issuer.WithWebhookUrl(Request), message));
    }

    /// <summary>
    /// Shows an issuer.
    /// </summary>
    /// <param name="id">The issuer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the issuer.</returns>
    [HttpGet("{id:guid}", Name = "swiss-ebill.issuers.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<EbillSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var issuer = await mediator.Send(new GetEbillIssuerQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(issuer.WithWebhookUrl(Request), message));
    }

    /// <summary>
    /// Saves an issuer.
    /// </summary>
    /// <param name="id">The issuer.</param>
    /// <param name="body">The settings.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the issuer.</returns>
    [HttpPut("{id:guid}", Name = "swiss-ebill.issuers.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveEbillSettingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EbillSettingPayload.Parse(body, id).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var issuer = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.saved", "The Swiss eBill settings were saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(issuer.WithWebhookUrl(Request), message));
    }

    /// <summary>
    /// Deletes an issuer that is not the default one and has no transmissions.
    /// </summary>
    /// <param name="id">The issuer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200; 409 for the default issuer or one in use.</returns>
    [HttpDelete("{id:guid}", Name = "swiss-ebill.issuers.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteEbillIssuerCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.issuer_deleted", "The eBill issuer was deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Makes an issuer the default one.
    /// </summary>
    /// <param name="id">The issuer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the issuer.</returns>
    [HttpPost("{id:guid}/make-default", Name = "swiss-ebill.issuers.make-default")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MakeDefault(Guid id, CancellationToken cancellationToken)
    {
        var issuer = await mediator.Send(new MakeDefaultEbillIssuerCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.issuer_default_set", "The issuer is now the default one.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(issuer.WithWebhookUrl(Request), message));
    }

    /// <summary>
    /// Verifies the gateway connection of an issuer.
    /// </summary>
    /// <param name="id">The issuer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the outcome.</returns>
    [HttpPost("{id:guid}/test-connection", Name = "swiss-ebill.issuers.test-connection")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillConnectionTestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TestConnection(Guid id, CancellationToken cancellationToken)
    {
        var test = await mediator.Send(new TestEbillConnectionCommand(id), cancellationToken).ConfigureAwait(false);
        var connected = test.Result.IsConnected();
        var message = await messages.TranslateAsync(
            connected ? "swiss_ebill.messages.connection_ok" : "swiss_ebill.messages.connection_failed",
            connected ? "The eBill gateway is reachable and accepted the credentials." : "The eBill gateway test failed.",
            cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(test with { Settings = test.Settings.WithWebhookUrl(Request) }, message));
    }

    /// <summary>
    /// Issues a new webhook secret for an issuer, returned once.
    /// </summary>
    /// <param name="id">The issuer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the issuer and the new secret.</returns>
    [HttpPost("{id:guid}/rotate-webhook-secret", Name = "swiss-ebill.issuers.rotate-webhook-secret")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [RedactStoredResponse("webhook_secret")]
    [ProducesResponseType<ApiResponse<EbillSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RotateWebhookSecret(Guid id, CancellationToken cancellationToken)
    {
        var issuer = await mediator.Send(new RotateEbillWebhookSecretCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.secret_rotated", "A new webhook secret was issued. Copy it now: it is not shown again.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(issuer.WithWebhookUrl(Request), message));
    }
}

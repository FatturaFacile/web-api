// <copyright file="DocumentTrustSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DocumentTrust;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The settings of the preservation archive (retention years and time stamp authority) and the signing settings of the company.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/document-trust")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DocumentTrustSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "document_trust";
    private const string SigningModule = "integrations";

    /// <summary>Reads the settings of the preservation archive: the years each class of document is kept, the confirmation of the accountant and the time stamp authority (without its credentials).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("preservation-settings", Name = "document-trust.preservation-settings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PreservationSettingsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Preservation(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPreservationSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.settings_retrieved", "Preservation settings retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves the settings of the preservation archive (owners and administrators). A field that is absent stays as it is: retention_years (class to years, 1 to 100), confirmed_by_accountant, notes and timestamp (tsa_url must be a public https address, tsa_username, tsa_password, tsa_provider_name, tsa_declared_qualified). Packages closed afterwards are kept for the years of their class.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("preservation-settings", Name = "document-trust.preservation-settings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdatePreservation([FromBody] JsonElement body, [FromServices] IValidator<SavePreservationSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DocumentTrustSettingsPayload.PreservationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.settings_saved", "Preservation settings saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads how the company signs documents: the driver and whether a certificate is stored (never the certificate or the key).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settings", Name = "document-trust.settings.show")]
    [ModuleAccess(SigningModule)]
    [ProducesResponseType<ApiResponse<DocumentSigningSettingsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Signing(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDocumentSigningSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.signing_settings_retrieved", "Signing settings retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Chooses how the company signs documents (owners and administrators): driver "local", or "cades" with the certificate and the private key as PEM (and the passphrase of the key). The certificate is checked against its key and must not have expired.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("settings", Name = "document-trust.settings.update")]
    [ModuleAccess(SigningModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DocumentSigningSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateSigning([FromBody] JsonElement body, [FromServices] IValidator<SaveDocumentSigningSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DocumentTrustSettingsPayload.SigningAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.signing_settings_saved", "Signing settings saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

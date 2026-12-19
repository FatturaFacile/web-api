// <copyright file="SignatureValidatorController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ElectronicSignature;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The validator of signed documents and the trusted lists it relies on, module "electronic_signature" (Laravel
/// "SignatureValidatorController"). Send an "Idempotency-Key" header to make the retries of the synchronisation safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/signatures")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SignatureValidatorController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "electronic_signature";

    /// <summary>Reads the state of the trusted lists: when each was synchronised, with which outcome and how many trust anchors it holds.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("trust-lists", Name = "signatures.trust-lists.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SignatureTrustListsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TrustLists(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSignatureTrustListsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.listed", "Signature envelopes loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the trusted lists again; send "source" (eu or ch) to read only one. A list that fails keeps its previous anchors.</summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response; 502 when every list asked for failed.</returns>
    [HttpPost("trust-lists/sync", Name = "signatures.trust-lists.sync")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SignatureTrustListsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> SyncTrustLists([FromServices] IValidator<SyncSignatureTrustListsCommand> validator, CancellationToken cancellationToken)
    {
        var body = await SignatureRequestBody.ReadAsync(Request, cancellationToken).ConfigureAwait(false);
        var reader = new JsonFieldReader();
        var command = new SyncSignatureTrustListsCommand(reader.ReadString(body.Fields, "source").Value);
        command = await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.trustListsSynced", "The trusted lists were synchronised.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Validates the signatures of an uploaded "file" (pdf, p7m, p7s, p7 or xml, up to 15 MiB) against the trusted lists.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("validator", Name = "signatures.validator")]
    [ModuleAccess(Module)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<SignatureValidationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Validate(CancellationToken cancellationToken)
    {
        var body = await SignatureRequestBody.ReadAsync(Request, cancellationToken).ConfigureAwait(false);
        ReadOnlyMemory<byte>? content = null;
        if (body.File is not null)
        {
            content = await SignaturePayload.ReadFileAsync(body.File, ValidateSignatureFileQueryValidator.MaxBytes, cancellationToken).ConfigureAwait(false);
        }

        var query = new ValidateSignatureFileQuery(body.File?.FileName, content);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.validated", "The signatures of the file were validated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

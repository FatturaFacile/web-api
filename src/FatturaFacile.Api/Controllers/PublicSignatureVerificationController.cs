// <copyright file="PublicSignatureVerificationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.ElectronicSignature;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The public verification of a signed document (Laravel "PublicVerificationController"): by the verification code printed on it, by
/// the SHA-256 of the file or by the file itself. Nothing personal beyond the names of the signers is disclosed.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public/signatures")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.ElectronicSignaturePortalPolicy)]
public sealed class PublicSignatureVerificationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Verifies a signed document. Send "code", "sha256" or a "file" (JSON or multipart); the file wins over the hash and the hash over the code.</summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response; a document the platform does not know answers 200 with "found" false.</returns>
    [HttpPost("verify", Name = "signatures.public.verify")]
    [Consumes("application/json", "multipart/form-data")]
    [ProducesResponseType<ApiResponse<SignatureVerificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "The route is public and changes nothing.")]
    public async Task<IActionResult> Verify([FromServices] IValidator<VerifySignatureQuery> validator, CancellationToken cancellationToken)
    {
        var body = await SignatureRequestBody.ReadAsync(Request, cancellationToken).ConfigureAwait(false);
        var reader = new JsonFieldReader();
        ReadOnlyMemory<byte>? file = null;
        if (body.File is not null)
        {
            file = await SignaturePayload.ReadFileAsync(body.File, 25600 * 1024, cancellationToken).ConfigureAwait(false);
        }

        var query = new VerifySignatureQuery(reader.ReadString(body.Fields, "code").Value, reader.ReadString(body.Fields, "sha256").Value, file);
        query = await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = result.Found
            ? await messages.TranslateAsync("signatures.message.verified", "The document is known to the platform.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("signatures.message.verifyNotFound", "The platform has no record of this document.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

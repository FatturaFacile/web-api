// <copyright file="SignatureProvidersController.cs" company="Fattura Facile">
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
/// The signature provider configurations of the company, module "electronic_signature". The credentials are sealed and never returned:
/// the responses only list the names of those that are set. Send an "Idempotency-Key" header to make the retries of a write safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/signatures/providers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SignatureProvidersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "electronic_signature";

    /// <summary>Lists the provider configurations, the default first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "signatures.providers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SignatureProviderConfigDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSignatureProvidersQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.listed", "Signature envelopes loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a provider configuration. The body is JSON or a multipart form with the PKCS#12 "certificate" and its password.</summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "signatures.providers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("application/json", "multipart/form-data")]
    [ProducesResponseType<ApiResponse<SignatureProviderConfigDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromServices] IValidator<SaveSignatureProviderCommand> validator, CancellationToken cancellationToken)
    {
        var body = await SignatureRequestBody.ReadAsync(Request, cancellationToken).ConfigureAwait(false);
        var command = await SignatureConfigPayload.ProviderAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a provider configuration; the credentials and the certificate that are not sent are kept.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "signatures.providers.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("application/json", "multipart/form-data")]
    [ProducesResponseType<ApiResponse<SignatureProviderConfigDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromServices] IValidator<SaveSignatureProviderCommand> validator, CancellationToken cancellationToken)
    {
        var body = await SignatureRequestBody.ReadAsync(Request, cancellationToken).ConfigureAwait(false);
        var command = await SignatureConfigPayload.ProviderAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a provider configuration, unless an open envelope still uses it.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "signatures.providers.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSignatureProviderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.deleted", "Deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Tests the connection of a provider configuration and records the outcome on it.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/test", Name = "signatures.providers.test")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SignatureProviderConfigDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Test(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TestSignatureProviderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = string.Equals(result.LastTestStatus, TestSignatureProviderCommandHandler.Ok, StringComparison.Ordinal)
            ? await messages.TranslateAsync("signatures.message.testOk", "Connection successful.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("signatures.message.testFailed", "Connection failed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

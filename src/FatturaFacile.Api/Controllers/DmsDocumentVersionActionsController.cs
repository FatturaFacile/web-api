// <copyright file="DmsDocumentVersionActionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DocumentManagement;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>What can be done with one version of a document: restoring it and checking its file.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/dms/documents/{id:guid}/versions/{versionId:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DmsDocumentVersionActionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "documents";

    /// <summary>Stores the file of an earlier version as the next version, so the history is kept; the current version is refused (409), and so are a legal hold and a lock held by another user (422). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The document.</param>
    /// <param name="versionId">The version to restore.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("restore", Name = "dms.versions.restore")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DmsDocumentVersionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Restore(
        Guid id,
        Guid versionId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RestoreDocumentVersionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await DmsPayload.RestoreVersionAsync(id, versionId, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.version_restored", "Version restored.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Compares the SHA-256 recorded for a version with the hash of its file in the vault now; a file that is gone or cannot be decrypted is not intact.</summary>
    /// <param name="id">The document.</param>
    /// <param name="versionId">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("verify", Name = "dms.versions.verify")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DmsVersionVerificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Verify(Guid id, Guid versionId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VerifyDocumentVersionQuery(id, versionId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.version_verified", "Version checked.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

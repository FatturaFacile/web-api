// <copyright file="DmsDocumentGovernanceController.cs" company="Fattura Facile">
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

namespace FatturaFacile.Api.Controllers;

/// <summary>The legal hold of a document and its links to other records.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/dms/documents/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DmsDocumentGovernanceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "documents";

    /// <summary>Freezes a document until the hold is released; owners and administrators only (403). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The document.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("legal-hold", Name = "dms.documents.legal-hold.place")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DmsDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PlaceLegalHold(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PlaceLegalHoldCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DmsDocumentPayload.LegalHoldAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.legal_hold_placed", "Legal hold placed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lifts the legal hold of a document; owners and administrators only (403).</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("legal-hold", Name = "dms.documents.legal-hold.release")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DmsDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReleaseLegalHold(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReleaseLegalHoldCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.legal_hold_released", "Legal hold released.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the records a document is linked to, with their names.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("links", Name = "dms.documents.links.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DmsLinkDetailDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Links(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDocumentLinksQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.links_listed", "Links loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Links a document to a document, contact, invoice or rfq of the company; linking twice keeps one link. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The document.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("links", Name = "dms.documents.link")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DmsDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Link(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddDocumentLinkCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DmsDocumentPayload.LinkAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.document_linked", "Document linked.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Removes a link of a document.</summary>
    /// <param name="id">The document.</param>
    /// <param name="linkId">The link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("links/{linkId:guid}", Name = "dms.documents.unlink")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Unlink(Guid id, Guid linkId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RemoveDocumentLinkCommand(id, linkId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.link_removed", "Link removed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}

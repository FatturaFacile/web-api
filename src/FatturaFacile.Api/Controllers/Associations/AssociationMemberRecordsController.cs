// <copyright file="AssociationMemberRecordsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Associations.MemberArea;
using FatturaFacile.Application.Associations.MemberRecords;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>
/// Documents, fees, receipts and authorizations of the member area under /api/v1/association-area.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/association-area")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class AssociationMemberRecordsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the documents shared with a person.</summary>
    /// <param name="id">The member identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents.</returns>
    [HttpGet("members/{id:guid}/documents", Name = "associations.area.members.documents")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AreaDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Documents(Guid id, [FromHeader(Name = "X-Area-Token")] string? areaToken, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMemberDocumentsQuery(areaToken, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.documents_loaded", "Documents retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads a document shared with a person.</summary>
    /// <param name="memberId">The member identifier.</param>
    /// <param name="id">The document identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("members/{memberId:guid}/documents/{id:guid}/download", Name = "associations.area.members.documents.download")]
    [Produces("application/octet-stream")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadDocument(Guid memberId, Guid id, [FromHeader(Name = "X-Area-Token")] string? areaToken, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadMemberDocumentQuery(areaToken, memberId, id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Lists the fees, instalments and standing of a person.</summary>
    /// <param name="id">The member identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The fees.</returns>
    [HttpGet("members/{id:guid}/fees", Name = "associations.area.members.fees")]
    [ProducesResponseType<ApiResponse<AreaFeesDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Fees(Guid id, [FromHeader(Name = "X-Area-Token")] string? areaToken, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMemberFeesQuery(areaToken, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.fees_loaded", "Fees retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the receipts of a person.</summary>
    /// <param name="id">The member identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipts.</returns>
    [HttpGet("members/{id:guid}/receipts", Name = "associations.area.members.receipts")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AreaReceiptDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Receipts(Guid id, [FromHeader(Name = "X-Area-Token")] string? areaToken, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMemberReceiptsQuery(areaToken, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.receipts_loaded", "Receipts retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads a receipt as PDF.</summary>
    /// <param name="id">The receipt identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file.</returns>
    [HttpGet("receipts/{id:guid}/pdf", Name = "associations.area.receipts.pdf")]
    [Produces("application/pdf")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReceiptPdf(Guid id, [FromHeader(Name = "X-Area-Token")] string? areaToken, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetAreaReceiptPdfQuery(areaToken, id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Signs an authorization of a minor in care, as their guardian.</summary>
    /// <param name="memberId">The minor member identifier.</param>
    /// <param name="id">The authorization identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="payload">The typed name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The signed authorization.</returns>
    [HttpPost("members/{memberId:guid}/authorizations/{id:guid}/sign", Name = "associations.area.members.authorizations.sign")]
    [ProducesResponseType<ApiResponse<AreaAuthorizationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> SignAuthorization(
        Guid memberId,
        Guid id,
        [FromHeader(Name = "X-Area-Token")] string? areaToken,
        [FromBody] SignAssociationAuthorizationPayload payload,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return SignCoreAsync(memberId, id, areaToken, payload, cancellationToken);
    }

    private async Task<IActionResult> SignCoreAsync(
        Guid memberId,
        Guid id,
        string? areaToken,
        SignAssociationAuthorizationPayload payload,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new SignAuthorizationCommand(
                areaToken,
                memberId,
                id,
                payload.SignedName ?? string.Empty,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                Request.Headers.UserAgent.ToString()),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.authorization_signed", "Authorization signed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

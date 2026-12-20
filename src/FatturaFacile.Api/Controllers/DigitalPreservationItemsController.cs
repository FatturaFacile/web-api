// <copyright file="DigitalPreservationItemsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DigitalPreservation;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The documents kept in the digital preservation batches.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/preservation")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DigitalPreservationItemsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "digital_preservation";

    /// <summary>Lists the documents kept in the batches, in the order of the batches; batch_id and search (in the file name, the number and the counterpart) narrow the list and per_page runs from 1 to 100 (25 by default). The search is written in the access log.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("items", Name = "digital-preservation.items.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PreservationBatchItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListPreservationItemsQuery(GridRequestReader.Read(Request.Query), query.ReadGuid("batch_id"), query.ReadText("search"), RemoteAddress());
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("digital_preservation.message.items_listed", "Preserved documents retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Downloads one document of a sealed batch as its distribution package (PDD), a ZIP archive with the file, its description and its Merkle proof, after the file was read back and compared with its sealed hash; a file that is not intact answers 409.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The archive.</returns>
    [HttpGet("items/{id:guid}/export-pdd", Name = "digital-preservation.items.export")]
    [ModuleAccess(Module)]
    [Produces("application/zip", "application/json")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ExportPdd(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportPreservationItemQuery(id, RemoteAddress()), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Reads the Merkle proof of a document of a sealed batch: the steps that fold the sealed hash of the file into the sealed root. The file is not read again.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("items/{id:guid}/merkle-proof", Name = "digital-preservation.items.merkle-proof")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PreservationMerkleProofDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> MerkleProof(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPreservationItemProofQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.proof_retrieved", "Merkle proof retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Checks one document of a sealed batch: its file in the vault and its place in the Merkle tree. A failed check is a 200 with result failed.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("items/{id:guid}/verify", Name = "digital-preservation.items.verify")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationItemVerificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Verify(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VerifyPreservationItemCommand(id, RemoteAddress()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.item_verified", "Preserved document verified.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string? RemoteAddress() => HttpContext.Connection.RemoteIpAddress?.ToString();
}

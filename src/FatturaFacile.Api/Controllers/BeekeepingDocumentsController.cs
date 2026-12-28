// <copyright file="BeekeepingDocumentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Beekeeping;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The PDF documents of the beekeeping module.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/beekeeping/documents")]
[Produces("application/pdf")]
[RequireTenantContext]
public sealed class BeekeepingDocumentsController(ISender mediator) : ControllerBase
{
    private const string Module = BeekeepingApiariesController.Module;

    /// <summary>Prints the QR label sheet of hives.</summary>
    /// <param name="apiaryId">The apiary to print.</param>
    /// <param name="hiveIds">The hives to print ("hive_ids").</param>
    /// <param name="bracketHiveIds">The hives to print ("hive_ids[]").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file.</returns>
    [HttpGet("hive-qr-sheet", Name = "beekeeping.documents.qr-sheet")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> QrSheet(
        [FromQuery(Name = "apiary_id")] string? apiaryId,
        [FromQuery(Name = "hive_ids")] string[]? hiveIds,
        [FromQuery(Name = "hive_ids[]")] string[]? bracketHiveIds,
        CancellationToken cancellationToken)
    {
        string[] ids = [.. hiveIds ?? [], .. bracketHiveIds ?? []];
        var query = new GetHiveQrSheetQuery(apiaryId, ids, $"{Request.Scheme}://{Request.Host}{Request.PathBase}");
        return Inline(await mediator.Send(query, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Prints the jar label of a jarring run.</summary>
    /// <param name="id">The jarring run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file.</returns>
    [HttpGet("jarring-runs/{id:guid}/label", Name = "beekeeping.documents.jar-label")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> JarLabel(Guid id, CancellationToken cancellationToken) =>
        Inline(await mediator.Send(new GetJarLabelQuery(id), cancellationToken).ConfigureAwait(false));

    /// <summary>Prints the veterinary treatment register.</summary>
    /// <param name="year">The year.</param>
    /// <param name="apiaryId">The apiary.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file.</returns>
    [HttpGet("varroa-register", Name = "beekeeping.documents.varroa-register")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> VarroaRegister([FromQuery] string? year, [FromQuery(Name = "apiary_id")] string? apiaryId, CancellationToken cancellationToken) =>
        Inline(await mediator.Send(new GetVarroaRegisterDocumentQuery(year, apiaryId), cancellationToken).ConfigureAwait(false));

    /// <summary>Prints the accompanying document of a movement.</summary>
    /// <param name="id">The movement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file.</returns>
    [HttpGet("movements/{id:guid}", Name = "beekeeping.documents.movement")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Movement(Guid id, CancellationToken cancellationToken) =>
        Inline(await mediator.Send(new GetMovementDocumentQuery(id), cancellationToken).ConfigureAwait(false));

    /// <summary>Prints a census declaration.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file.</returns>
    [HttpGet("census/{id:guid}", Name = "beekeeping.documents.census")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Census(Guid id, CancellationToken cancellationToken) =>
        Inline(await mediator.Send(new GetCensusDocumentQuery(id), cancellationToken).ConfigureAwait(false));

    /// <summary>Prints the HACCP sheet of an extraction batch.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file.</returns>
    [HttpGet("batches/{id:guid}/haccp", Name = "beekeeping.documents.haccp")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Haccp(Guid id, CancellationToken cancellationToken) =>
        Inline(await mediator.Send(new GetHaccpSheetQuery(id), cancellationToken).ConfigureAwait(false));

    private FileContentResult Inline(BeekeepingFile file)
    {
        var disposition = new ContentDispositionHeaderValue("inline");
        disposition.SetHttpFileName(file.FileName);
        Response.Headers.ContentDisposition = disposition.ToString();
        return File(file.Content.ToArray(), file.ContentType);
    }
}

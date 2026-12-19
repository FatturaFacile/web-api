// <copyright file="DmsDocumentOcrController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The text recognition and the field extraction of a document.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/dms/documents/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DmsDocumentOcrController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "documents";

    /// <summary>Reads the text of the current version of a document; plain text files and the text layer of PDF files are read, other files give a failed job.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("ocr", Name = "dms.ocr.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DmsOcrJobDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Queue(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new QueueOcrCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.ocr_run", "Text recognition finished.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the OCR job of a document; include_text=true adds the recognised text. 404 until the text was read.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("ocr", Name = "dms.ocr.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DmsOcrJobDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var flag = new QueryReader(Request.Query).ReadText("include_text");
        var includeText = string.Equals(flag, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(flag, "1", StringComparison.Ordinal);
        var result = await mediator.Send(new GetOcrQuery(id, includeText), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.ocr_loaded", "OCR job loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Proposes the fields of the current version of a document (number, date, total, currency, VAT number, IBAN) from its text; the text never leaves the application. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("extractions", Name = "dms.extractions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DmsExtractionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ProposeExtraction(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ProposeExtractionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.extraction_proposed", "Fields proposed.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the extractions of a document, newest first.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("extractions", Name = "dms.extractions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DmsExtractionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Extractions(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListExtractionsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.extractions_listed", "Extractions loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

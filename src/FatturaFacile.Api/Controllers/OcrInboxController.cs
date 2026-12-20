// <copyright file="OcrInboxController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.OcrExtraction;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.OcrExtraction;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The review inbox of the document extraction: the jobs, their review and their confirmation.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ocr-inbox")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OcrInboxController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "ocr_inbox";

    /// <summary>Lists the jobs of the review inbox, newest first; status narrows the list to one state and job_id to one job.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "ocr-inbox.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OcrJobDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListOcrInboxQuery(GridRequestReader.Read(Request.Query), query.ReadText("status"), query.ReadGuid("job_id"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("ocr_extraction.message.listed", "Extraction jobs retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Queues a document of the document manager for extraction. A document that already has a job that is not finished returns that job. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body: dms_document_id and, optionally, document_category.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("documents", Name = "ocr-inbox.enqueue")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OcrJobDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Enqueue([FromBody] JsonElement body, [FromServices] IValidator<EnqueueOcrExtractionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await OcrExtractionPayload.EnqueueAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ocr_extraction.message.enqueued", "Document queued for extraction.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows a job with what was read, the saved draft, the confirmed review and the signed link of the source file.</summary>
    /// <param name="id">The job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "ocr-inbox.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<OcrJobDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOcrJobQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ocr_extraction.message.loaded", "Extraction job retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Confirms the reviewed document of a job that waits for a review. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The job.</param>
    /// <param name="body">The reviewed document: header, totals, lines and the optional matches.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/confirm", Name = "ocr-inbox.confirm")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OcrJobDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ConfirmOcrExtractionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await OcrExtractionPayload.ConfirmAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ocr_extraction.message.confirmed", "Document confirmed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves the review of a job without confirming it.</summary>
    /// <param name="id">The job.</param>
    /// <param name="body">The reviewed document, with the same fields as the confirmation.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}/draft", Name = "ocr-inbox.draft")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OcrJobDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveDraft(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveOcrDraftCommand> validator, CancellationToken cancellationToken)
    {
        var command = await OcrExtractionPayload.DraftAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ocr_extraction.message.draft_saved", "Draft saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Rejects the document of a job that was not confirmed.</summary>
    /// <param name="id">The job.</param>
    /// <param name="body">The request body: reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/reject", Name = "ocr-inbox.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OcrJobDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RejectOcrExtractionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await OcrExtractionPayload.RejectAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ocr_extraction.message.rejected", "Document rejected.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the document of a job again with the engines of the company; a job that was confirmed or rejected is final. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/rerun", Name = "ocr-inbox.rerun")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OcrJobDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Rerun(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RerunOcrExtractionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ocr_extraction.message.rerun", "Document read again.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

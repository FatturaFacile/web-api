// <copyright file="DocumentTrustPreservationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DocumentTrust;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The preserved documents, their records and the access log of the preservation archive.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/document-trust")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DocumentTrustPreservationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "document_trust";

    /// <summary>Hands a document of the document manager to the preservation: its current file is hashed and a record is kept; the same content again returns the same record. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body: document_id and, optionally, document_type (dms_document).</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("preservation", Name = "document-trust.preserve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preserve([FromBody] JsonElement body, [FromServices] IValidator<PreserveDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DocumentTrustPayload.PreserveAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.preserved", "Document preserved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the preservation records of a document (document_id is required), newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("preservation", Name = "document-trust.preservation")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PreservationRecordDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Records(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(new ListPreservationRecordsQuery(GridRequestReader.Read(Request.Query), query.ReadGuid("document_id")), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("document_trust.message.records_listed", "Preservation records retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Lists the access log of the archive, newest first, narrowed by package_id and action.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("preservation-access-logs", Name = "document-trust.preservation-access-logs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PreservationAccessLogDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AccessLogs(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListPreservationAccessLogsQuery(GridRequestReader.Read(Request.Query), query.ReadGuid("package_id"), query.ReadText("action"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("document_trust.message.access_log_listed", "Access log retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Searches the preserved documents and writes the search in the access log: document_class, package_id, number, counterpart, vat_number, date_from, date_to and sha256 narrow the result; per_page runs from 1 to 100.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("preservation-items", Name = "document-trust.preservation-items.search")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PreservationItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Items(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new SearchPreservationItemsQuery(
            GridRequestReader.Read(Request.Query),
            query.ReadText("document_class"),
            query.ReadGuid("package_id"),
            query.ReadText("number"),
            query.ReadText("counterpart"),
            query.ReadText("vat_number"),
            query.ReadDate("date_from"),
            query.ReadDate("date_to"),
            query.ReadText("sha256"),
            HttpContext.Connection.RemoteIpAddress?.ToString());
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("document_trust.message.items_found", "Preserved documents found.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}

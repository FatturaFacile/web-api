// <copyright file="DmsDossiersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DocumentManagement;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The dossiers: the documents linked to a contact, an invoice or another record of the company.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/dms/dossiers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DmsDossiersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "documents";

    /// <summary>Lists the types of record that have a dossier; each comes with the translation key of its name.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "dms.dossiers.types")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DmsDossierTypeDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Types(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDossierTypesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.dossier_types_listed", "Dossier types loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the documents of the dossier of a record that the caller may see, newest first; q, folder_id, document_type, source, confidential, date_from and date_to narrow the list.</summary>
    /// <param name="type">The type of the record.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{type}/{id:guid}/documents", Name = "dms.dossiers.documents")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DmsDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Documents(string type, Guid id, CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListDossierDocumentsQuery(
            type,
            id,
            GridRequestReader.Read(Request.Query),
            query.ReadText("q"),
            query.ReadGuid("folder_id"),
            query.ReadText("document_type"),
            query.ReadText("source"),
            query.ReadText("confidential"),
            query.ReadDate("date_from"),
            query.ReadDate("date_to"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("dms.message.listed", "Documents loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Files up to 20 files (form field "files") as new documents linked to the record; each file is answered with "created" or, when its content is already stored and allow_duplicate is not sent, "duplicate". Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="type">The type of the record.</param>
    /// <param name="id">The record.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{type}/{id:guid}/documents", Name = "dms.dossiers.upload")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DmsDossierUploadResultDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Upload(string type, Guid id, [FromServices] IValidator<UploadDossierDocumentsCommand> validator, CancellationToken cancellationToken)
    {
        var form = await Request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
        var command = await DmsDossierPayload.UploadAsync(type, id, form, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.dossier_uploaded", "Files processed.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Counts what the dossier of a record holds: documents, confidential ones, size, latest filing and documents by type.</summary>
    /// <param name="type">The type of the record.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{type}/{id:guid}/summary", Name = "dms.dossiers.summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DmsDossierSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Summary(string type, Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDossierSummaryQuery(type, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.dossier_summary_loaded", "Dossier loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

// <copyright file="DmsSearchController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The search of the document manager.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/dms/search")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DmsSearchController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "documents";

    /// <summary>Searches the documents the caller may see, newest first: q looks in the title, description, file names and the text read from the files and fills the snippet; linkable_type, linkable_id, document_type, folder_id, tags (every name), date_from, date_to, signature_status, source and confidential narrow the result; per_page runs from 5 to 100.</summary>
    /// <param name="tags">The tag names, as tags=a&amp;tags=b.</param>
    /// <param name="tagsList">The tag names, as tags[]=a&amp;tags[]=b.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "dms.search")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DmsDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "tags")] string[]? tags, [FromQuery(Name = "tags[]")] string[]? tagsList, CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var names = (tags ?? []).Concat(tagsList ?? []).Where(t => !string.IsNullOrWhiteSpace(t)).ToList();
        var request = new SearchDocumentsQuery(
            GridRequestReader.Read(Request.Query),
            query.ReadText("q"),
            query.ReadText("linkable_type"),
            query.ReadGuid("linkable_id"),
            query.ReadText("document_type"),
            query.ReadGuid("folder_id"),
            names.Count == 0 ? null : names,
            query.ReadDate("date_from"),
            query.ReadDate("date_to"),
            query.ReadText("signature_status"),
            query.ReadText("source"),
            query.ReadText("confidential"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("dms.message.search_done", "Documents found.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}

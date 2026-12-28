// <copyright file="AssociationBooksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Books;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The books of the association and the searchable archive.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationBooksController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Shows a book: members, volunteers, meetings or protocol.</summary>
    /// <param name="book">The book.</param>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Book retrieved.</returns>
    [HttpGet("books/{book}", Name = "associations.books.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LegalBookDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(string book, [FromQuery] int? year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLegalBookQuery(book, year), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.book_loaded", "Book retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Exports a book as CSV.</summary>
    /// <param name="book">The book.</param>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file.</returns>
    [HttpGet("books/{book}/csv", Name = "associations.books.csv")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Csv(string book, [FromQuery] int? year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportLegalBookCsvQuery(book, year), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    /// <summary>Exports a book as PDF.</summary>
    /// <param name="book">The book.</param>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file.</returns>
    [HttpGet("books/{book}/pdf", Name = "associations.books.pdf")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pdf(string book, [FromQuery] int? year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportLegalBookPdfQuery(book, year), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    /// <summary>Searches meetings, minutes and protocol.</summary>
    /// <param name="q">The text.</param>
    /// <param name="from">From this day.</param>
    /// <param name="to">Up to this day.</param>
    /// <param name="body">The body.</param>
    /// <param name="memberId">The member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Archive results retrieved.</returns>
    [HttpGet("archive", Name = "associations.archive")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ArchiveEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Archive([FromQuery] string? q, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] string? body, [FromQuery(Name = "member_id")] Guid? memberId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SearchArchiveQuery(q, from, to, body, memberId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.archive_loaded", "Archive results retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}

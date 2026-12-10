// <copyright file="InventoryBookController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Book;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The inventory book of the active tenant (Laravel "InventoryBookController", module "inventory"): the year-end "libro inventari" with
/// its reconciliation against the general ledger, and its immutable, checksummed exports.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/book")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryBookController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;
    private const string CsvType = "text/csv; charset=UTF-8";

    /// <summary>
    /// Builds the inventory book: the quantities per item, lot and warehouse at a date, valued with the method of the item and
    /// reconciled with the ledger balance. With "format=csv" the rows are returned as a ";" separated UTF-8 attachment.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The book, or its CSV.</returns>
    [HttpGet("", Name = "inventory.book.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InventoryBookDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Show([FromServices] IValidator<GetInventoryBookQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = await reader.EnsureTypesAsync(BookPayload.Show(InventoryQuery.AsObject(Request.Query), reader), validator, cancellationToken).ConfigureAwait(false);
        var book = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (string.Equals(query.Format.Value, "csv", StringComparison.Ordinal))
        {
            return CsvFile(InventoryBookSerializer.ToCsv(book), query.Year.Value!.Value);
        }

        var message = await messages.TranslateAsync("inventory.book.retrieved", "Inventory book retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(book, message));
    }

    /// <summary>
    /// Lists the stored exports of the inventory book, newest first, with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exports.</returns>
    [HttpGet("exports", Name = "inventory.book.exports.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InventoryBookExportDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Exports(CancellationToken cancellationToken)
    {
        var year = InventoryQuery.WholeNumber(Request.Query, "year");
        var result = await mediator.Send(new ListInventoryBookExportsQuery(GridRequestReader.Read(Request.Query), year), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.book.exports_listed", "Inventory book exports retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Stores an immutable export of the inventory book, with the SHA-256 of its payload. It needs the "inventory.book.export"
    /// permission. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The year, the valuation date, the warehouse and the closed-period requirement.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The export.</returns>
    [HttpPost("exports", Name = "inventory.book.exports.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryBookExportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreExport([FromBody] JsonElement body, [FromServices] IValidator<CreateInventoryBookExportCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(BookPayload.Export(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var export = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.book.export_created", "Inventory book export stored successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(export, message));
    }

    /// <summary>
    /// Downloads a stored export of the inventory book as CSV, with its checksum in the "X-Content-Checksum" header. It needs the
    /// "inventory.book.export" permission.
    /// </summary>
    /// <param name="id">The export.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV attachment.</returns>
    [HttpGet("exports/{id:guid}/download", Name = "inventory.book.exports.download")]
    [ModuleAccess(Module)]
    [Produces("text/csv")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var download = await mediator.Send(new DownloadInventoryBookExportQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers["X-Content-Checksum"] = download.Checksum;
        return CsvFile(download.Csv, download.Year);
    }

    private FileContentResult CsvFile(string content, int year) =>
        File(Encoding.UTF8.GetBytes(content), CsvType, $"inventory-book-{year.ToString(System.Globalization.CultureInfo.InvariantCulture)}.csv");
}

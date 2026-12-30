// <copyright file="DataExportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DataExport;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.DataExport;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The direct downloads and the spreadsheet import (module "exports").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(DataExportRoutes.Root)]
[RequireTenantContext]
public sealed class DataExportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string CrmModule = "crm";

    /// <summary>Downloads the FatturaPA files of a period of at most one year, with an index.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The archive.</returns>
    [HttpGet("accountant-archive", Name = "exports.accountant-archive")]
    [ModuleAccess(DataExportRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AccountantArchive([FromQuery] string? from, [FromQuery] string? to, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadAccountantArchiveCommand(from, to), cancellationToken).ConfigureAwait(false);
        return Attachment(file);
    }

    /// <summary>Downloads a dataset as CSV.</summary>
    /// <param name="dataset">invoices, purchases, payments or contacts.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("csv/{dataset:regex(^(invoices|purchases|payments|contacts)$)}", Name = "exports.csv")]
    [ModuleAccess(DataExportRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Csv(string dataset, [FromQuery] string? from, [FromQuery] string? to, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadDatasetCsvCommand(dataset, from, to), cancellationToken).ConfigureAwait(false);
        return Attachment(file);
    }

    /// <summary>Reads the headers of an upload and suggests the mapping.</summary>
    /// <param name="dataset">The dataset.</param>
    /// <param name="file">The CSV or XLSX file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    [HttpPost("imports/preview", Name = "exports.imports.preview")]
    [ModuleAccess(DataExportRoutes.Module, ModuleAccessLevel.Write)]
    [ModuleAccess(CrmModule, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(SpreadsheetUpload.MaxRequestBytes)]
    [ProducesResponseType<ApiResponse<SpreadsheetImportPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Preview([FromForm] string? dataset, IFormFile? file, CancellationToken cancellationToken)
    {
        var content = await SpreadsheetUpload.ContentAsync(file, cancellationToken).ConfigureAwait(false);
        var mapped = SpreadsheetUpload.Mapping(Request.Form).Count > 0;
        var result = await mediator.Send(new PreviewSpreadsheetImportQuery(dataset, file?.FileName, content, mapped), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_export.messages.preview_ready", "Preview ready.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Imports the valid rows of an upload.</summary>
    /// <param name="dataset">The dataset.</param>
    /// <param name="file">The CSV or XLSX file.</param>
    /// <param name="dryRun">Whether to only check ("1" or "true").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("imports", Name = "exports.imports.store")]
    [ModuleAccess(DataExportRoutes.Module, ModuleAccessLevel.Write)]
    [ModuleAccess(CrmModule, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(SpreadsheetUpload.MaxRequestBytes)]
    [ProducesResponseType<ApiResponse<SpreadsheetImportResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Import(
        [FromForm] string? dataset,
        IFormFile? file,
        [FromForm(Name = "dry_run")] string? dryRun,
        CancellationToken cancellationToken)
    {
        var content = await SpreadsheetUpload.ContentAsync(file, cancellationToken).ConfigureAwait(false);
        var check = string.Equals(dryRun, "1", StringComparison.Ordinal) || string.Equals(dryRun, "true", StringComparison.OrdinalIgnoreCase);
        var command = new ImportSpreadsheetCommand(dataset, file?.FileName, content, SpreadsheetUpload.Mapping(Request.Form), check);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = check
            ? await messages.TranslateAsync("data_export.messages.import_checked", "Import checked.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("data_export.messages.import_completed", "Import completed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private FileContentResult Attachment(DataExportFile file)
    {
        Response.Headers.CacheControl = "private, no-store";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}

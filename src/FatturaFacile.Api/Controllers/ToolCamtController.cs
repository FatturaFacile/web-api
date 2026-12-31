// <copyright file="ToolCamtController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Tools;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Tools.CamtStatement;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The account statement viewer of the "Tools" section. The statements are read in memory and never stored, neither by the
/// application nor by the idempotency store.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ToolsRoutes.Root + "/camt-statement")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ToolCamtController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string FormType = "multipart/form-data";

    private const string CsvType = "text/csv";

    private const string UploadJustification = "Statement files of up to 25 MiB are accepted; the request stays limited just above that.";

    /// <summary>Reads camt.052, camt.053 and camt.054 files, or ZIP archives of them ("files").</summary>
    /// <param name="files">The files.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statements and their movements.</returns>
    [HttpPost("read", Name = "tools.camt-statement.read")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [Consumes(FormType)]
    [SuppressMessage("Security", "S5693:Limit the content length of HTTP requests", Justification = UploadJustification)]
    [RequestSizeLimit(CamtLimits.MaxRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = CamtLimits.MaxRequestBytes)]
    [ProducesResponseType<ApiResponse<CamtViewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Read(IFormFileCollection? files, CancellationToken cancellationToken)
    {
        var view = await mediator.Send(new ReadCamtFilesQuery(await ContentAsync(files, cancellationToken).ConfigureAwait(false)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tools.messages.statements_read", "Statements read.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(view, message));
    }

    /// <summary>Exports movements of the same files as CSV.</summary>
    /// <param name="files">The files.</param>
    /// <param name="rows">The row numbers to export, separated by commas; all when omitted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file.</returns>
    [HttpPost("csv", Name = "tools.camt-statement.csv")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [Consumes(FormType)]
    [SuppressMessage("Security", "S5693:Limit the content length of HTTP requests", Justification = UploadJustification)]
    [RequestSizeLimit(CamtLimits.MaxRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = CamtLimits.MaxRequestBytes)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, CsvType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Csv(IFormFileCollection? files, [FromForm] string? rows, CancellationToken cancellationToken)
    {
        var query = new ExportCamtCsvQuery(await ContentAsync(files, cancellationToken).ConfigureAwait(false), RowNumbers(rows));
        var file = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private static List<int>? RowNumbers(string? rows)
    {
        if (string.IsNullOrWhiteSpace(rows))
        {
            return null;
        }

        // Anything that is not a row number selects nothing.
        var written = rows.Split(',', StringSplitOptions.RemoveEmptyEntries);
        return [.. written.Select(row => int.TryParse(row, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : -1)];
    }

    private static async Task<IReadOnlyList<CamtFile>> ContentAsync(IFormFileCollection? files, CancellationToken cancellationToken)
    {
        List<CamtFile> content = [];
        foreach (var file in files ?? (IEnumerable<IFormFile>)[])
        {
            var buffer = new MemoryStream();
            await using (buffer.ConfigureAwait(false))
            {
                await file.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
                content.Add(new CamtFile(file.FileName, buffer.ToArray()));
            }
        }

        return content;
    }
}

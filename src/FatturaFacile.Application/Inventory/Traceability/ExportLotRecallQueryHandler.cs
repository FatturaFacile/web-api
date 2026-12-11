// <copyright file="ExportLotRecallQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Inventory.Shared;
using MediatR;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Handles <see cref="ExportLotRecallQuery"/> (the legacy "StockLotController@exportRecall"): the CSV dossier. The PDF dossier
/// needs the document renderer, which is not ported, so it is refused.
/// </summary>
/// <param name="access">The recall guard.</param>
/// <param name="builder">The dossier builder.</param>
public sealed class ExportLotRecallQueryHandler(LotRecallAccess access, LotRecallReportBuilder builder)
    : IRequestHandler<ExportLotRecallQuery, LotRecallExportFile>
{
    /// <inheritdoc/>
    public Task<LotRecallExportFile> Handle(ExportLotRecallQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LotRecallExportFile> HandleCoreAsync(ExportLotRecallQuery query, CancellationToken cancellationToken)
    {
        var lot = await access.FindAllowedAsync(query.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(query.Format?.Trim(), "pdf", StringComparison.OrdinalIgnoreCase))
        {
            throw InventoryErrors.PdfNotAvailable();
        }

        var report = await builder.BuildAsync(lot, LotRecallOptions.ReportOnly, cancellationToken).ConfigureAwait(false);
        return new LotRecallExportFile(
            "recall-dossier-" + lot.LotNumber + ".csv",
            "text/csv; charset=UTF-8",
            Encoding.UTF8.GetBytes(LotRecallCsvWriter.Write(report)));
    }
}

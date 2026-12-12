// <copyright file="DownloadLotCoaQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Handles <see cref="DownloadLotCoaQuery"/>: a lot without an uploaded certificate, or whose file is gone, is a 404.
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="storage">The file storage.</param>
public sealed class DownloadLotCoaQueryHandler(IRepository<StockLot> lots, SafetySheetFileStorage storage)
    : IRequestHandler<DownloadLotCoaQuery, SafetySheetFile>
{
    /// <inheritdoc/>
    public Task<SafetySheetFile> Handle(DownloadLotCoaQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SafetySheetFile> HandleCoreAsync(DownloadLotCoaQuery query, CancellationToken cancellationToken)
    {
        var lot = await lots.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockLot), query.Id);
        if (!lot.HasCoa)
        {
            throw new EntityNotFoundException("Certificate of Analysis not found for this lot.");
        }

        var name = string.IsNullOrWhiteSpace(lot.CoaOriginalName) ? "coa-" + lot.LotNumber + ".pdf" : lot.CoaOriginalName;
        return await storage.LoadAsync(lot.CoaDocumentPath!, name, lot.CoaMimeType ?? SafetySheetUploadRules.PdfMimeType, cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="ExportDossierQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="ExportDossierQuery"/>.</summary>
/// <param name="store">The store.</param>
/// <param name="exporter">The exporter.</param>
public sealed class ExportDossierQueryHandler(DossierStore store, DossierExporter exporter) : IRequestHandler<ExportDossierQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportDossierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(ExportDossierQuery request, CancellationToken cancellationToken)
    {
        var dossier = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var view = await store.ViewAsync(dossier, cancellationToken).ConfigureAwait(false);
        return await exporter.ExportAsync(view, request.Format ?? "pdf", request.Section ?? DossierTableLayout.All, cancellationToken).ConfigureAwait(false);
    }
}

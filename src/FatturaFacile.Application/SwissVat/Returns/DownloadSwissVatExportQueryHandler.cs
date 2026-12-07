// <copyright file="DownloadSwissVatExportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Handles <see cref="DownloadSwissVatExportQuery"/>: the stored document as an XML file.
/// </summary>
/// <param name="exports">The export repository.</param>
public sealed class DownloadSwissVatExportQueryHandler(IRepository<SwissVatXmlExport> exports)
    : IRequestHandler<DownloadSwissVatExportQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(DownloadSwissVatExportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(DownloadSwissVatExportQuery query, CancellationToken cancellationToken)
    {
        var export = await exports.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.ExportMissing();
        return new LedgerExportFile(Encoding.UTF8.GetBytes(export.XmlPayload), "application/xml", export.FileName);
    }
}

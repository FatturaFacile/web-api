// <copyright file="DownloadTaxSwissPain001QueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="DownloadTaxSwissPain001Query"/>.</summary>
/// <param name="exports">The payment orders.</param>
public sealed class DownloadTaxSwissPain001QueryHandler(IRepository<TaxPain001Export> exports)
    : IRequestHandler<DownloadTaxSwissPain001Query, TaxFileDto>
{
    /// <inheritdoc/>
    public Task<TaxFileDto> Handle(DownloadTaxSwissPain001Query request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxFileDto> HandleCoreAsync(DownloadTaxSwissPain001Query request, CancellationToken cancellationToken)
    {
        var export = await exports.GetByIdAsync(request.ExportId, cancellationToken).ConfigureAwait(false);
        return export is { IsDeleted: false }
            ? new TaxFileDto(Encoding.UTF8.GetBytes(export.XmlContent), "application/xml", export.MessageId + ".xml")
            : throw TaxPaymentErrors.PainExportNotFound();
    }
}

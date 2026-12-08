// <copyright file="UnavailableEbillCourtesyPdfRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Payload;

/// <summary>
/// The default renderer while the invoice PDF pipeline is not ported: no courtesy PDF is attached.
/// </summary>
public sealed class UnavailableEbillCourtesyPdfRenderer : IEbillCourtesyPdfRenderer
{
    /// <inheritdoc />
    public Task<EbillCourtesyPdf?> RenderAsync(EbillInvoiceData data, CancellationToken cancellationToken) =>
        Task.FromResult<EbillCourtesyPdf?>(null);
}

// <copyright file="IEbillCourtesyPdfRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Payload;

/// <summary>
/// Renders the courtesy PDF of an eBill.
/// </summary>
public interface IEbillCourtesyPdfRenderer
{
    /// <summary>
    /// Renders the PDF.
    /// </summary>
    /// <param name="data">The invoice data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF, or <see langword="null"/> when the host cannot render invoices.</returns>
    public Task<EbillCourtesyPdf?> RenderAsync(EbillInvoiceData data, CancellationToken cancellationToken);
}

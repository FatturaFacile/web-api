// <copyright file="ISupplierPaymentFileExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.PaymentFiles;

/// <summary>
/// Exports the open balance of supplier invoices into an ISO 20022 pain.001 payment file through the treasury module (Laravel
/// "ExportSupplierPaymentsAction"). The treasury module (bank accounts and payment batches) is not ported: the
/// infrastructure registers an implementation that answers 503 until it is.
/// </summary>
public interface ISupplierPaymentFileExporter
{
    /// <summary>
    /// Generates the payment file of the invoices; the batch becomes exported, nothing is paid until a pain.002 import or a
    /// manual confirmation on the batch.
    /// </summary>
    /// <param name="command">The validated request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The generated file.</returns>
    public Task<SupplierPaymentFileDto> ExportAsync(ExportSupplierPaymentFileCommand command, CancellationToken cancellationToken);
}

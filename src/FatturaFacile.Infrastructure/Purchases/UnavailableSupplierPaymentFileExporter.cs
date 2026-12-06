// <copyright file="UnavailableSupplierPaymentFileExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.PaymentFiles;

namespace FatturaFacile.Infrastructure.Purchases;

/// <summary>
/// Default <see cref="ISupplierPaymentFileExporter"/>: the treasury module that builds pain.001 files is not ported, so the
/// export answers 503.
/// </summary>
public sealed class UnavailableSupplierPaymentFileExporter : ISupplierPaymentFileExporter
{
    /// <summary>
    /// The error code of the 503 answer.
    /// </summary>
    public const string UnavailableCode = "payment_file_export_unavailable";

    /// <inheritdoc/>
    public Task<SupplierPaymentFileDto> ExportAsync(ExportSupplierPaymentFileCommand command, CancellationToken cancellationToken) =>
        Task.FromException<SupplierPaymentFileDto>(new ServiceUnavailableException(UnavailableCode, "The payment file export is not available: the treasury module is not enabled."));
}

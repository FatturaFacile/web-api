// <copyright file="ExportSupplierPaymentFileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Purchases.PaymentFiles;

/// <summary>
/// Handles <see cref="ExportSupplierPaymentFileCommand"/> through the treasury exporter.
/// </summary>
/// <param name="exporter">The payment file exporter.</param>
public sealed class ExportSupplierPaymentFileCommandHandler(ISupplierPaymentFileExporter exporter)
    : IRequestHandler<ExportSupplierPaymentFileCommand, SupplierPaymentFileDto>
{
    /// <inheritdoc/>
    public Task<SupplierPaymentFileDto> Handle(ExportSupplierPaymentFileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return exporter.ExportAsync(request, cancellationToken);
    }
}

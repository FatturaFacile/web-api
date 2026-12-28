// <copyright file="ExportPaymentSlipQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.SwissFiscal;
using MediatR;

namespace FatturaFacile.Application.Tools.PaymentSlip;

/// <summary>Handles <see cref="ExportPaymentSlipQuery"/>.</summary>
/// <param name="encoder">Encodes the QR code.</param>
public sealed class ExportPaymentSlipQueryHandler(IQrCodeEncoder encoder) : IRequestHandler<ExportPaymentSlipQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportPaymentSlipQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var (slip, bill) = PaymentSlipBuilder.Build(request.Input);
        if (bill is null)
        {
            throw ToolErrors.Incomplete();
        }

        var pdf = QrBillSlipPdf.Write(bill, billInformation: null, encoder.Encode(slip.Payload!), request.Input.Language);
        return Task.FromResult(new LedgerExportFile(pdf, "application/pdf", "qr-payment-slip.pdf"));
    }
}

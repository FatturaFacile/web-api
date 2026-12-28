// <copyright file="PreviewFiscalReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="PreviewFiscalReceiptCommand"/>.</summary>
/// <param name="devices">The devices.</param>
/// <param name="drafts">The draft factory.</param>
/// <param name="gateway">The device gateway.</param>
public sealed class PreviewFiscalReceiptCommandHandler(IRepository<FiscalPrinterDevice> devices, FiscalReceiptDraftFactory drafts, FiscalDeviceGateway gateway) : IRequestHandler<PreviewFiscalReceiptCommand, FiscalReceiptPreviewDto>
{
    /// <inheritdoc/>
    public Task<FiscalReceiptPreviewDto> Handle(PreviewFiscalReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalReceiptPreviewDto> HandleCoreAsync(PreviewFiscalReceiptCommand request, CancellationToken cancellationToken)
    {
        var id = request.FiscalDeviceId!.Value;
        var device = await devices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw FiscalRule.Broken("fiscal_device_id", "device_not_found", "The selected device does not exist.");
        var draft = await drafts.ForSaleAsync(request, device.Id, cancellationToken).ConfigureAwait(false);
        var prepared = FiscalComplianceRules.Prepare(draft, device);
        return new FiscalReceiptPreviewDto
        {
            DocumentType = draft.DocumentType,
            TotalAmount = prepared.TotalAmount,
            CashAmount = prepared.CashAmount,
            ElectronicAmount = prepared.ElectronicAmount,
            CashRoundingDelta = prepared.CashRoundingDelta,
            CashRoundingStep = string.Equals(prepared.CountryCode, "CH", StringComparison.Ordinal) ? SwissCashRounding.Step : null,
            VatBreakdown = prepared.VatBreakdown,
            Payload = gateway.Builder(device).BuildReceipt(prepared, device),
            PayloadFormat = FiscalDriverProtocols.PayloadFormatOf(device.DriverProtocol),
            UidMwst = prepared.UidMwst,
            LotteryBarcode = prepared.LotteryCode is { } code ? new FiscalBarcodeDto("CODE128", code) : null,
        };
    }
}

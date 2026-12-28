// <copyright file="EmitFiscalReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="EmitFiscalReceiptCommand"/>; a till order has at most one live sale receipt.</summary>
/// <param name="devices">The devices.</param>
/// <param name="emissions">The documents.</param>
/// <param name="drafts">The draft factory.</param>
/// <param name="issuer">The issuer.</param>
/// <param name="presenter">The presenter.</param>
public sealed class EmitFiscalReceiptCommandHandler(
    IRepository<FiscalPrinterDevice> devices,
    IRepository<FiscalReceiptEmission> emissions,
    FiscalReceiptDraftFactory drafts,
    FiscalReceiptIssuer issuer,
    FiscalReceiptPresenter presenter) : IRequestHandler<EmitFiscalReceiptCommand, FiscalReceiptDto>
{
    /// <inheritdoc/>
    public Task<FiscalReceiptDto> Handle(EmitFiscalReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalReceiptDto> HandleCoreAsync(EmitFiscalReceiptCommand request, CancellationToken cancellationToken)
    {
        var id = request.FiscalDeviceId!.Value;
        var key = request.IdempotencyKey!.Trim();
        var replay = await issuer.ReplayAsync(
            key,
            e => e.FiscalDeviceId == id && e.PosOrderId == request.PosOrderId && string.Equals(e.DocumentType, FiscalDocumentTypes.SaleReceipt, StringComparison.Ordinal),
            cancellationToken).ConfigureAwait(false);
        if (replay is not null)
        {
            return await presenter.DetailAsync(replay, cancellationToken).ConfigureAwait(false);
        }

        var device = await devices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw FiscalRule.Broken("fiscal_device_id", "device_not_found", "The selected device does not exist.");
        var draft = await drafts.ForSaleAsync(request, device.Id, cancellationToken).ConfigureAwait(false);
        var emission = await issuer.IssueAsync(device, draft, key, token => GuardAsync(draft.PosOrderId, token), decorate: null, cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(emission, CancellationToken.None).ConfigureAwait(false);
    }

    private async Task GuardAsync(Guid? orderId, CancellationToken cancellationToken)
    {
        if (orderId is not null && await emissions.AnyAsync(
            e => e.PosOrderId == orderId && e.DocumentType == FiscalDocumentTypes.SaleReceipt && e.TransmissionStatus != FiscalTransmissionStatuses.Failed,
            cancellationToken).ConfigureAwait(false))
        {
            throw FiscalRule.Broken("pos_order_id", "order_already_emitted", "The order already has a fiscal receipt.");
        }
    }
}

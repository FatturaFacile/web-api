// <copyright file="RetailTicketPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Reads a till order as a retail ticket.</summary>
/// <param name="lines">The order lines.</param>
/// <param name="payments">The payments.</param>
/// <param name="promotions">The promotions applied.</param>
/// <param name="returned">The returned lines.</param>
public sealed class RetailTicketPresenter(
    IRepository<PosOrderLine> lines,
    IRepository<PosPaymentLine> payments,
    IRepository<RetailSalePromotion> promotions,
    IRepository<RetailReturnLine> returned)
{
    /// <summary>Presents an order.</summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ticket.</returns>
    public Task<RetailTicketDto> PresentAsync(PosOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return PresentCoreAsync(order, cancellationToken);
    }

    private static string Method(string tender) => string.Equals(tender, PosTenderTypes.CardEft, StringComparison.Ordinal) ? RetailPaymentMethods.Card : tender;

    private async Task<RetailTicketDto> PresentCoreAsync(PosOrder order, CancellationToken cancellationToken)
    {
        var sold = (await lines.ListAsync(l => l.PosOrderId == order.Id, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.Position).ToList();
        var ids = sold.Select(l => l.Id).ToArray();
        var back = (await returned.ListAsync(l => ids.Contains(l.PosSaleItemId), cancellationToken).ConfigureAwait(false))
            .GroupBy(l => l.PosSaleItemId)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.Quantity));
        var paid = (await payments.ListAsync(p => p.PosOrderId == order.Id, cancellationToken).ConfigureAwait(false)).OrderBy(p => p.Id).ToList();
        var applied = await promotions.ListAsync(p => p.PosSaleId == order.Id, cancellationToken).ConfigureAwait(false);
        var cash = paid.Where(p => string.Equals(p.TenderType, PosTenderTypes.Cash, StringComparison.Ordinal)).Sum(p => p.Amount);
        var other = paid.Sum(p => p.Amount) - cash;
        var kind = other == 0m ? "cash" : "card";
        return new RetailTicketDto
        {
            Id = order.Id,
            PosSessionId = order.PosSessionId,
            ClientUuid = order.ClientOfflineUuid,
            ReceiptNumber = order.OrderNumber,
            OfflineReceiptNumber = order.OfflineReceiptNumber,
            Status = order.Status,
            ContactId = order.CustomerId,
            TotalNet = order.SubtotalNet,
            TotalTax = order.TotalVat,
            TotalGross = order.TotalGross,
            PaymentMethod = cash != 0m && other != 0m ? "mixed" : kind,
            Items =
            [
                .. sold.Select(l =>
                {
                    var given = back.GetValueOrDefault(l.Id);
                    return new RetailTicketItemViewDto(l.Id, l.ProductId, l.Description, l.Quantity, l.UnitPriceNet, l.VatRate, l.PromotionDiscount, l.LineTotalGross, given, l.Quantity - given);
                }),
            ],
            Payments = [.. paid.Select(p => new RetailTicketPaymentDto(Method(p.TenderType), p.Amount, p.GiftCardCode ?? p.TerminalTransactionRef))],
            Promotions = [.. applied.OrderBy(p => p.Id).Select(p => new RetailTicketPromotionDto(p.Code, p.Name, p.DiscountNet))],
            CreatedAt = order.IssuedAt,
        };
    }
}

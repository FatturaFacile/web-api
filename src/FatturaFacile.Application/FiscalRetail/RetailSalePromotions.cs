// <copyright file="RetailSalePromotions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Applies the running promotions to the lines of a till sale and records which were used.</summary>
/// <param name="promotions">The running promotions.</param>
/// <param name="applications">The promotions applied to sales.</param>
public sealed class RetailSalePromotions(RetailPromotionReader promotions, IRepository<RetailSalePromotion> applications)
{
    /// <summary>Takes the discounts off the lines, so that documents, ledger and returns all see the discounted amounts.</summary>
    /// <param name="lines">The priced lines, not stored yet.</param>
    /// <param name="moment">The moment of the sale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The promotions applied.</returns>
    public Task<IReadOnlyList<RetailAppliedPromotionDto>> ApplyAsync(IReadOnlyList<PosOrderLine> lines, DateTimeOffset? moment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return ApplyCoreAsync(lines, moment, cancellationToken);
    }

    /// <summary>Stages the record of the promotions of a sale.</summary>
    /// <param name="saleId">The sale.</param>
    /// <param name="applied">The promotions applied.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(Guid saleId, IReadOnlyList<RetailAppliedPromotionDto> applied, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(applied);
        return RecordCoreAsync(saleId, applied, cancellationToken);
    }

    private async Task<IReadOnlyList<RetailAppliedPromotionDto>> ApplyCoreAsync(IReadOnlyList<PosOrderLine> lines, DateTimeOffset? moment, CancellationToken cancellationToken)
    {
        var running = await promotions.RunningAsync(moment, cancellationToken).ConfigureAwait(false);
        var cart = lines.Select(l => new PromotionCartLine(l.ProductId, l.Quantity, l.UnitPriceNet * (1m - (l.DiscountPercent / 100m)), l.VatRate)).ToList();
        var applied = RetailPromotionEngine.Evaluate(cart, running);
        foreach (var (index, amount) in applied.SelectMany(a => a.LineShares))
        {
            var line = lines[index];
            line.PromotionDiscount += amount;
            line.NetAmount -= amount;
            line.VatAmount = PosTotals.Money(line.NetAmount * line.VatRate / 100m);
            line.LineTotalGross = line.NetAmount + line.VatAmount;
        }

        return applied;
    }

    private async Task RecordCoreAsync(Guid saleId, IReadOnlyList<RetailAppliedPromotionDto> applied, CancellationToken cancellationToken)
    {
        foreach (var promotion in applied)
        {
            await applications.AddAsync(
                new RetailSalePromotion
                {
                    PosSaleId = saleId,
                    PromotionId = promotion.PromotionId,
                    Code = promotion.Code,
                    Name = promotion.Name,
                    DiscountNet = promotion.DiscountNet,
                },
                cancellationToken).ConfigureAwait(false);
        }
    }
}

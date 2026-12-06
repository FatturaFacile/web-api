// <copyright file="PreviewOrderPricingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using MediatR;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Prices one order line without saving anything (Laravel "PurchaseOrderFulfilmentController::pricingPreview").
/// </summary>
public sealed class PreviewOrderPricingQueryHandler : IRequestHandler<PreviewOrderPricingQuery, PurchasePricingPreviewDto>
{
    /// <inheritdoc/>
    public Task<PurchasePricingPreviewDto> Handle(PreviewOrderPricingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(Price(request.Input));
    }

    private static PurchasePricingPreviewDto Price(PurchasePricingInput input)
    {
        var quantity = ProcurementDecimal.Round(input.Quantity.Value!.Value, 4);
        var price = ProcurementDecimal.Round(input.UnitPrice.Value!.Value, 4);
        var steps = PurchasePricing.NormalizeCascade(input.DiscountCascade.Value);
        var factor = PurchasePricing.ConversionFactor(input.UomConversionFactor.Value);
        var rate = ProcurementDecimal.Round(input.ExchangeRate.Value ?? 1m, 6);
        var taxRate = ProcurementDecimal.Round(input.TaxRate.Value ?? 0m);
        var net = PurchasePricing.LineNet(quantity, price, steps);
        var tax = PurchasePricing.Tax(net, taxRate);
        var netUnit = PurchasePricing.NetUnitPrice(price, steps);
        return new PurchasePricingPreviewDto(
            [.. steps.Select(step => ProcurementDecimal.Text(step, 4))],
            ProcurementDecimal.Text(PurchasePricing.EffectivePercent(steps), 4),
            ProcurementDecimal.Text(netUnit, 4),
            ProcurementDecimal.Text(net),
            ProcurementDecimal.Text(tax),
            ProcurementDecimal.Text(net + tax),
            ProcurementDecimal.Text(PurchasePricing.ToBase(quantity, factor), 4),
            ProcurementDecimal.Text(PurchasePricing.PricePerBaseUnit(netUnit, factor), 6),
            ProcurementDecimal.Text(PurchasePricing.ToCompanyCurrency(net, rate)));
    }
}

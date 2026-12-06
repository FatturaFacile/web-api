// <copyright file="PreviewOrderPricingQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PreviewOrderPricingQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_PricesALineWithTheDiscountCascade()
    {
        var input = Input(10m, 100m) with
        {
            DiscountCascade = new Optional<IReadOnlyList<decimal>?>([20m, 10m, 5m]),
            TaxRate = ProcurementOpt.M(22m),
        };

        var preview = await _harness.Send(new PreviewOrderPricingQuery(input));

        Assert.Equal(["20.0000", "10.0000", "5.0000"], preview.DiscountCascade);
        Assert.Equal(("31.6000", "68.4000", "684.00"), (preview.EffectiveDiscountPercent, preview.NetUnitPrice, preview.LineNetAmount));
        Assert.Equal(("150.48", "834.48", "684.00"), (preview.LineTaxAmount, preview.LineTotalAmount, preview.LineNetAmountCompanyCurrency));
        Assert.Equal(("10.0000", "68.400000"), (preview.QuantityBase, preview.NetPricePerBaseUnit));
    }

    [Fact]
    public async Task Handle_ConvertsToTheBaseUnitAndTheCompanyCurrency()
    {
        var input = Input(10m, 100m) with
        {
            UomConversionFactor = ProcurementOpt.M(12m),
            ExchangeRate = ProcurementOpt.M(1.1m),
        };

        var preview = await _harness.Send(new PreviewOrderPricingQuery(input));

        Assert.Equal(("120.0000", "8.333333"), (preview.QuantityBase, preview.NetPricePerBaseUnit));
        Assert.Equal(("1000.00", "0.00", "1000.00", "1100.00"), (preview.LineNetAmount, preview.LineTaxAmount, preview.LineTotalAmount, preview.LineNetAmountCompanyCurrency));
        Assert.Empty(preview.DiscountCascade);
        Assert.Equal("0.0000", preview.EffectiveDiscountPercent);
    }

    [Fact]
    public async Task Handle_RefusesAnInvalidDiscountStep()
    {
        var input = Input(1m, 1m) with { DiscountCascade = new Optional<IReadOnlyList<decimal>?>([150m]) };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new PreviewOrderPricingQuery(input)));

        Assert.Contains("discount_cascade.0", error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesAConversionFactorOfZero()
    {
        var input = Input(1m, 1m) with { UomConversionFactor = ProcurementOpt.M(0m) };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new PreviewOrderPricingQuery(input)));

        Assert.Contains("uom_conversion_factor", error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RejectsANullQuery()
    {
        var handler = _harness.Service<IRequestHandler<PreviewOrderPricingQuery, PurchasePricingPreviewDto>>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(request: null!, CancellationToken.None));
    }

    private static PurchasePricingInput Input(decimal quantity, decimal unitPrice) => new()
    {
        Quantity = ProcurementOpt.M(quantity),
        UnitPrice = ProcurementOpt.M(unitPrice),
    };
}

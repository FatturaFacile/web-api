// <copyright file="CheckPurchasePricesQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PriceChecks;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CheckPurchasePricesQueryValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAnOrderWithLines() =>
        Assert.Empty(await _harness.ValidateAsync(Query(new PriceCheckInput { PurchaseOrderId = Guid.NewGuid(), Lines = [new PriceCheckLineInput { UnitPrice = 1m }] })));

    [Fact]
    public async Task Validate_AcceptsAnOrderWithAnInvoice() =>
        Assert.Empty(await _harness.ValidateAsync(Query(new PriceCheckInput { PurchaseOrderId = Guid.NewGuid(), PassiveInvoiceId = Guid.NewGuid(), TolerancePercent = 0m })));

    [Fact]
    public async Task Validate_TheOrderIsRequired()
    {
        var errors = await _harness.ValidateAsync(Query(new PriceCheckInput { PassiveInvoiceId = Guid.NewGuid() }));

        Assert.Equal("The purchase order id field is required.", Assert.Single(errors["purchase_order_id"]));
    }

    [Fact]
    public async Task Validate_TheInvoiceIsRequiredWhenThereAreNoLines()
    {
        var errors = await _harness.ValidateAsync(Query(new PriceCheckInput { PurchaseOrderId = Guid.NewGuid() }));

        Assert.Equal("The passive invoice id field is required when lines is not present.", Assert.Single(errors["passive_invoice_id"]));
    }

    [Fact]
    public async Task Validate_TheToleranceCannotBeNegative()
    {
        var errors = await _harness.ValidateAsync(Query(new PriceCheckInput { PurchaseOrderId = Guid.NewGuid(), PassiveInvoiceId = Guid.NewGuid(), TolerancePercent = -0.01m }));

        Assert.Equal("The tolerance percent field must be at least 0.", Assert.Single(errors["tolerance_percent"]));
    }

    [Fact]
    public async Task Validate_AnEmptyListOfLinesIsRefused()
    {
        var errors = await _harness.ValidateAsync(Query(new PriceCheckInput { PurchaseOrderId = Guid.NewGuid(), Lines = [] }));

        Assert.Equal("The lines field must have at least 1 items.", Assert.Single(errors["lines"]));
    }

    [Fact]
    public async Task Validate_EveryLineNeedsAUnitPriceAndLimitedTexts()
    {
        var errors = await _harness.ValidateAsync(Query(new PriceCheckInput
        {
            PurchaseOrderId = Guid.NewGuid(),
            Lines =
            [
                new PriceCheckLineInput { UnitPrice = 1m },
                new PriceCheckLineInput
                {
                    Code = new string('c', CheckPurchasePricesQueryValidator.CodeMaxLength + 1),
                    Description = new string('d', CheckPurchasePricesQueryValidator.DescriptionMaxLength + 1),
                },
            ],
        }));

        Assert.Equal(["lines.1.unit_price", "lines.1.code", "lines.1.description"], errors.Keys);
    }

    private static CheckPurchasePricesQuery Query(PriceCheckInput input) => new(input);
}

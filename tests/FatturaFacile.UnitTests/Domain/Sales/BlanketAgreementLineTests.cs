// <copyright file="BlanketAgreementLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class BlanketAgreementLineTests
{
    [Fact]
    public void New_TruncatesTheAmountsAndStartsUncalled()
    {
        var agreement = Guid.NewGuid();

        var line = new BlanketAgreementLine(agreement, 2, " Widget ", 10.123456m, 5.123456m, 22.123456m);

        Assert.Equal((agreement, 2, "Widget"), (line.BlanketAgreementId, line.LineNumber, line.Description));
        Assert.Equal((10.1234m, 5.1234m, 22.1234m), (line.TargetQuantity, line.UnitPrice, line.TaxRate));
        Assert.Equal((0m, 0m, 0m, 0m, 0m), (line.CalledOffQuantity, line.CalledOffAmount, line.DeliveredQuantity, line.DiscountPercent, line.TargetAmount));
        Assert.Equal(("EA", null, null, null), (line.UnitOfMeasure, line.ProductId, line.DeliverySchedule, line.TenantId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void New_AcceptsTheTaxRateBounds(int taxRate) =>
        Assert.Equal(taxRate, Create(taxRate: taxRate).TaxRate);

    [Fact]
    public void New_RefusesABlankOrTooLongDescription()
    {
        Assert.Throws<ArgumentException>(() => new BlanketAgreementLine(Guid.NewGuid(), 1, " ", 1m, 1m, 0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BlanketAgreementLine(Guid.NewGuid(), 1, new string('d', BlanketAgreementLine.DescriptionMaxLength + 1), 1m, 1m, 0m));
    }

    [Fact]
    public void New_RefusesNegativeQuantitiesPricesOrOutOfRangeTaxRates()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(quantity: -1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(price: -1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(taxRate: -1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(taxRate: 101m));
    }

    [Fact]
    public void AssignTenantAndSetProduct_StoreTheirValues()
    {
        var tenant = Guid.NewGuid();
        var product = Guid.NewGuid();
        var line = Create();

        line.AssignTenant(tenant);
        line.SetProduct(product);

        Assert.Equal((tenant, product), (line.TenantId, line.ProductId));

        line.SetProduct(null);
        Assert.Null(line.ProductId);
    }

    [Fact]
    public void SetUom_KeepsTheTrimmedValueOrFallsBackToTheDefault()
    {
        var line = Create();

        line.SetUom(" KG ");
        Assert.Equal("KG", line.UnitOfMeasure);

        line.SetUom(" ");
        Assert.Equal("EA", line.UnitOfMeasure);

        line.SetUom("KG");
        line.SetUom(null);
        Assert.Equal("EA", line.UnitOfMeasure);
    }

    [Fact]
    public void SetUom_RefusesATooLongValue() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create().SetUom(new string('u', BlanketAgreementLine.UomMaxLength + 1)));

    [Fact]
    public void SetCommitment_TruncatesTheDiscountAndTheTargetAmount()
    {
        var line = Create();

        line.SetCommitment(12.123456m, 99.123456m);

        Assert.Equal((12.1234m, 99.1234m), (line.DiscountPercent, line.TargetAmount));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(101, 0)]
    [InlineData(10, -1)]
    public void SetCommitment_RefusesAnOutOfRangeDiscountOrANegativeAmount(int discount, int amount) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create().SetCommitment(discount, amount));

    [Fact]
    public void SetDeliverySchedule_KeepsTheTextOrClearsABlankOne()
    {
        var line = Create();

        line.SetDeliverySchedule(/*lang=json,strict*/ "[{\"date\":\"2026-07-01\"}]");
        Assert.Equal(/*lang=json,strict*/ "[{\"date\":\"2026-07-01\"}]", line.DeliverySchedule);

        line.SetDeliverySchedule("  ");
        Assert.Null(line.DeliverySchedule);

        line.SetDeliverySchedule("{}");
        line.SetDeliverySchedule(null);
        Assert.Null(line.DeliverySchedule);
    }

    [Fact]
    public void NetUnitPrice_AppliesTheDiscount()
    {
        var line = Create(price: 200m);
        line.SetCommitment(25m, 0m);

        Assert.Equal(150m, line.NetUnitPrice);
    }

    [Fact]
    public void AddCalledOff_AccumulatesAndReducesTheRemainingQuantity()
    {
        var line = Create(quantity: 100m);

        line.AddCalledOff(30m, 300m);
        line.AddCalledOff(10.55555m, 105.5555m);

        Assert.Equal((40.5555m, 405.5555m, 59.4445m), (line.CalledOffQuantity, line.CalledOffAmount, line.RemainingQuantity));
    }

    [Fact]
    public void RemainingQuantity_NeverGoesBelowZero()
    {
        var line = Create(quantity: 10m);

        line.AddCalledOff(12m, 120m);

        Assert.Equal(0m, line.RemainingQuantity);
    }

    [Fact]
    public void AddCalledOff_RefusesNegativeValues()
    {
        var line = Create();

        Assert.Throws<ArgumentOutOfRangeException>(() => line.AddCalledOff(-1m, 0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.AddCalledOff(0m, -1m));
    }

    [Fact]
    public void RestoreCalledOff_GivesTheValuesBackAndFloorsAtZero()
    {
        var line = Create(quantity: 100m);
        line.AddCalledOff(40m, 400m);

        line.RestoreCalledOff(10m, 100m);
        Assert.Equal((30m, 300m), (line.CalledOffQuantity, line.CalledOffAmount));

        line.RestoreCalledOff(50m, 500m);
        Assert.Equal((0m, 0m), (line.CalledOffQuantity, line.CalledOffAmount));
    }

    [Fact]
    public void RestoreCalledOff_RefusesNegativeValues()
    {
        var line = Create();

        Assert.Throws<ArgumentOutOfRangeException>(() => line.RestoreCalledOff(-1m, 0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.RestoreCalledOff(0m, -1m));
    }

    private static BlanketAgreementLine Create(decimal quantity = 10m, decimal price = 10m, decimal taxRate = 22m) =>
        new(Guid.NewGuid(), 1, "Widget", quantity, price, taxRate);
}

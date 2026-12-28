// <copyright file="CustomsTariffAndBillValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.ImportBills;
using FatturaFacile.Application.Customs.Tariffs;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.Customs;

/// <summary>The rules of the tariff grids, discounts and import bills.</summary>
public sealed class CustomsTariffAndBillValidatorTests
{
    /// <summary>A new grid needs its name, service and currency; a change needs none of them.</summary>
    [Fact]
    public void Grid_RequiresItsFieldsOnCreateOnly()
    {
        var validator = new SaveCustomsTariffGridCommandValidator();

        Assert.Equal(3, validator.Validate(new SaveCustomsTariffGridCommand()).Errors.Count);
        Assert.True(validator.Validate(new SaveCustomsTariffGridCommand { Id = Guid.NewGuid() }).IsValid);
        Assert.False(validator.Validate(new SaveCustomsTariffGridCommand { Id = Guid.NewGuid(), Currency = new Optional<string?>("FR"), IsActive = new Optional<bool?>(value: null) }).IsValid);
    }

    /// <summary>A rate needs basis and price, and ranges that do not invert.</summary>
    [Fact]
    public void Rate_ChecksBasisAndRanges()
    {
        var validator = new AddCustomsTariffRateCommandValidator();
        var valid = new AddCustomsTariffRateCommand { Basis = new("per_m3"), Rate = new(3m) };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.False(validator.Validate(new AddCustomsTariffRateCommand()).IsValid);
        Assert.False(validator.Validate(valid with { Basis = new("per_day") }).IsValid);
        Assert.False(validator.Validate(valid with { MinWeightKg = new(10m), MaxWeightKg = new(9m) }).IsValid);
        Assert.False(validator.Validate(valid with { MaxVolumeM3 = new(-1m) }).IsValid);
        Assert.False(validator.Validate(valid with { MinimumCharge = new Optional<decimal?>(value: null) }).IsValid);
    }

    /// <summary>A discount names a customer, a service and a percentage up to 100.</summary>
    [Fact]
    public void Discount_IsAPercentage()
    {
        var validator = new SaveCustomsServiceDiscountCommandValidator();
        var valid = new SaveCustomsServiceDiscountCommand { ContactId = new(Guid.NewGuid()), ServiceType = new("forwarding"), DiscountPercent = new(100m) };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.False(validator.Validate(new SaveCustomsServiceDiscountCommand()).IsValid);
        Assert.False(validator.Validate(valid with { DiscountPercent = new(100.01m) }).IsValid);
    }

    /// <summary>A bill needs number, date, currency, value, duty and VAT rate.</summary>
    [Fact]
    public void Bill_RequiresItsAmounts()
    {
        var validator = new CreateCustomsImportBillCommandValidator();
        var valid = new CreateCustomsImportBillCommand
        {
            BillNumber = new("B-1"),
            BillDate = new(new DateOnly(2026, 3, 2)),
            Currency = new("chf"),
            CustomsValue = new(0m),
            DutyAmount = new(0m),
            VatRate = new(8.1m),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(6, validator.Validate(new CreateCustomsImportBillCommand()).Errors.Count);
        Assert.False(validator.Validate(valid with { Currency = new("C1F") }).IsValid);
        Assert.False(validator.Validate(valid with { VatRate = new(101m) }).IsValid);
        Assert.False(validator.Validate(valid with { BillNumber = new(new string('x', 41)) }).IsValid);
    }
}

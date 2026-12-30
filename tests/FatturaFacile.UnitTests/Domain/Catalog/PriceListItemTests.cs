// <copyright file="PriceListItemTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class PriceListItemTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);

    [Fact]
    public void Constructor_StoresTheValuesAndDefaults()
    {
        var list = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var product = Guid.NewGuid();

        var item = new PriceListItem(list, tenant, product, 9.99m);

        Assert.Equal(list, item.PriceListId);
        Assert.Equal(tenant, item.TenantId);
        Assert.Equal(product, item.ProductId);
        Assert.Equal(9.99m, item.Price);
        Assert.Equal(1m, item.MinQuantity);
        Assert.Null(item.MaxQuantity);
        Assert.Null(item.DiscountCascade);
        Assert.Equal(DiscountModes.Multiplicative, item.DiscountMode);
        Assert.Null(item.ValidFrom);
        Assert.Null(item.ValidTo);
    }

    [Fact]
    public void Constructor_ZeroPrice_IsAccepted() =>
        Assert.Equal(0m, NewItem(0m).Price);

    [Fact]
    public void Constructor_NegativePrice_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewItem(-0.01m));

    [Fact]
    public void SetQuantityRange_StoresTheRange()
    {
        var item = NewItem();

        item.SetQuantityRange(5m, 10m);

        Assert.Equal(5m, item.MinQuantity);
        Assert.Equal(10m, item.MaxQuantity);
    }

    [Fact]
    public void SetQuantityRange_MissingMinimum_RestoresOne()
    {
        var item = NewItem();
        item.SetQuantityRange(5m, null);

        item.SetQuantityRange(null, null);

        Assert.Equal(1m, item.MinQuantity);
        Assert.Null(item.MaxQuantity);
    }

    [Fact]
    public void SetQuantityRange_MaximumEqualToMinimum_IsAccepted()
    {
        var item = NewItem();

        item.SetQuantityRange(3m, 3m);

        Assert.Equal(3m, item.MaxQuantity);
    }

    [Theory]
    [InlineData(0.0, null)]
    [InlineData(-1.0, null)]
    [InlineData(1.0, 0.0)]
    [InlineData(1.0, -1.0)]
    [InlineData(5.0, 4.0)]
    public void SetQuantityRange_Invalid_Throws(double min, double? max)
    {
        var item = NewItem();

        var exception = Assert.Throws<BusinessRuleViolationException>(() => item.SetQuantityRange(Math.Round((decimal)min, 8, MidpointRounding.ToEven), (decimal?)max));

        Assert.Equal(PriceListItem.InvalidRangeCode, exception.Code);
    }

    [Fact]
    public void SetDiscount_StoresTheNormalizedCascadeAndMode()
    {
        var item = NewItem();

        item.SetDiscount(" 10+5 ", DiscountModes.Additive);

        Assert.Equal("10+5", item.DiscountCascade);
        Assert.Equal(DiscountModes.Additive, item.DiscountMode);
    }

    [Fact]
    public void SetDiscount_MissingValues_ClearTheCascadeAndRestoreTheMode()
    {
        var item = NewItem();
        item.SetDiscount("10", DiscountModes.Additive);

        item.SetDiscount(" ", null);

        Assert.Null(item.DiscountCascade);
        Assert.Equal(DiscountModes.Multiplicative, item.DiscountMode);
    }

    [Fact]
    public void SetDiscount_UnknownMode_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewItem().SetDiscount("10", "OTHER"));

    [Fact]
    public void SetDiscount_MalformedCascade_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewItem().SetDiscount("10+", null));

    [Fact]
    public void SetDiscount_TooLongCascade_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewItem().SetDiscount(new string('1', DiscountModes.CascadeMaxLength + 1), null));

    [Fact]
    public void SetValidity_StoresTheWindow()
    {
        var item = NewItem();

        item.SetValidity(Day, Day);

        Assert.Equal(Day, item.ValidFrom);
        Assert.Equal(Day, item.ValidTo);
    }

    [Fact]
    public void SetValidity_OpenEnded_IsAccepted()
    {
        var item = NewItem();

        item.SetValidity(Day, null);
        item.SetValidity(null, Day);

        Assert.Null(item.ValidFrom);
        Assert.Equal(Day, item.ValidTo);
    }

    [Fact]
    public void SetValidity_EndBeforeStart_Throws()
    {
        var exception = Assert.Throws<BusinessRuleViolationException>(() => NewItem().SetValidity(Day, Day.AddDays(-1)));

        Assert.Equal(PriceListItem.InvalidRangeCode, exception.Code);
    }

    [Theory]
    [InlineData(0.5, false)]
    [InlineData(1, true)]
    [InlineData(10, true)]
    [InlineData(10.5, false)]
    public void Matches_ChecksTheQuantityRange(double quantity, bool expected)
    {
        var item = NewItem();
        item.SetQuantityRange(1m, 10m);

        Assert.Equal(expected, item.Matches(Math.Round((decimal)quantity, 8, MidpointRounding.ToEven), Day));
    }

    [Fact]
    public void Matches_UnlimitedMaximum_AcceptsAnyLargeQuantity() =>
        Assert.True(NewItem().Matches(1_000_000m, Day));

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(3, true)]
    [InlineData(5, true)]
    [InlineData(6, false)]
    public void Matches_ChecksTheValidityWindow(int offset, bool expected)
    {
        var item = NewItem();
        item.SetValidity(Day, Day.AddDays(5));

        Assert.Equal(expected, item.Matches(1m, Day.AddDays(offset)));
    }

    [Fact]
    public void Matches_OpenWindow_AcceptsAnyDate()
    {
        var fromOnly = NewItem();
        fromOnly.SetValidity(Day, null);
        var toOnly = NewItem();
        toOnly.SetValidity(null, Day);

        Assert.True(NewItem().Matches(1m, Day));
        Assert.True(fromOnly.Matches(1m, Day.AddYears(5)));
        Assert.False(fromOnly.Matches(1m, Day.AddDays(-1)));
        Assert.True(toOnly.Matches(1m, Day.AddYears(-5)));
        Assert.False(toOnly.Matches(1m, Day.AddDays(1)));
    }

    private static PriceListItem NewItem(decimal price = 10m) =>
        new(Guid.NewGuid(), null, Guid.NewGuid(), price);
}

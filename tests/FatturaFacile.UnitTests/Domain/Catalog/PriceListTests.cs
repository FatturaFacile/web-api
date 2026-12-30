// <copyright file="PriceListTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class PriceListTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);

    [Fact]
    public void Constructor_AppliesTheDefaults()
    {
        var list = new PriceList(" Retail ", " EUR ");

        Assert.Equal("Retail", list.Name);
        Assert.Equal("EUR", list.Currency);
        Assert.False(list.IsDefault);
        Assert.True(list.IsActive);
        Assert.Null(list.ValidFrom);
        Assert.Null(list.ValidTo);
        Assert.Null(list.ParentPriceListId);
        Assert.Null(list.PriceAdjustmentPercent);
        Assert.Null(list.Code);
        Assert.Equal(PriceListChannels.Default, list.Channel);
        Assert.Equal(PriceRoundingModes.None, list.RoundingMode);
        Assert.Equal(0, list.Priority);
        Assert.Null(list.TenantId);
    }

    [Fact]
    public void Constructor_BlankName_Throws() =>
        Assert.Throws<ArgumentException>(() => new PriceList(" ", "EUR"));

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_BlankCurrency_Throws(string currency) =>
        Assert.Throws<ArgumentException>(() => new PriceList("N", currency));

    [Fact]
    public void Constructor_NullCurrency_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new PriceList("N", null!));

    [Theory]
    [InlineData("EU")]
    [InlineData("EURO")]
    public void Constructor_CurrencyOfTheWrongLength_Throws(string currency) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PriceList("N", currency));

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var list = new PriceList("N", "EUR");
        var tenant = Guid.NewGuid();

        list.AssignTenant(tenant);

        Assert.Equal(tenant, list.TenantId);
    }

    [Fact]
    public void Rename_And_ChangeCurrency_NormalizeTheValues()
    {
        var list = new PriceList("N", "EUR");

        list.Rename(" New ");
        list.ChangeCurrency(" CHF ");

        Assert.Equal("New", list.Name);
        Assert.Equal("CHF", list.Currency);
        Assert.Throws<ArgumentException>(() => list.Rename(" "));
        Assert.Throws<ArgumentOutOfRangeException>(() => list.ChangeCurrency("CH"));
    }

    [Fact]
    public void SetDefault_And_SetActive_ToggleTheFlags()
    {
        var list = new PriceList("N", "EUR");

        list.SetDefault(true);
        list.SetActive(false);

        Assert.True(list.IsDefault);
        Assert.False(list.IsActive);
    }

    [Fact]
    public void SetValidity_StoresTheWindow()
    {
        var list = new PriceList("N", "EUR");

        list.SetValidity(Day, Day.AddDays(10));

        Assert.Equal(Day, list.ValidFrom);
        Assert.Equal(Day.AddDays(10), list.ValidTo);
    }

    [Fact]
    public void SetValidity_SameDayOrOpenEnded_IsAccepted()
    {
        var list = new PriceList("N", "EUR");

        list.SetValidity(Day, Day);
        list.SetValidity(Day, null);
        list.SetValidity(null, Day);
        list.SetValidity(null, null);

        Assert.Null(list.ValidFrom);
        Assert.Null(list.ValidTo);
    }

    [Fact]
    public void SetValidity_EndBeforeStart_Throws()
    {
        var list = new PriceList("N", "EUR");

        var exception = Assert.Throws<BusinessRuleViolationException>(() => list.SetValidity(Day, Day.AddDays(-1)));

        Assert.Equal(PriceList.InvalidValidityCode, exception.Code);
    }

    [Fact]
    public void SetParent_StoresTheParentAndTheAdjustment()
    {
        var list = new PriceList("N", "EUR");
        var parent = Guid.NewGuid();

        list.SetParent(parent, 12.5m);

        Assert.Equal(parent, list.ParentPriceListId);
        Assert.Equal(12.5m, list.PriceAdjustmentPercent);
    }

    [Fact]
    public void SetParent_AcceptsTheAdjustmentBoundariesAndNulls()
    {
        var list = new PriceList("N", "EUR");

        list.SetParent(null, PriceList.MinAdjustmentPercent);
        Assert.Equal(-100m, list.PriceAdjustmentPercent);

        list.SetParent(null, PriceList.MaxAdjustmentPercent);
        Assert.Equal(1000m, list.PriceAdjustmentPercent);

        list.SetParent(null, null);
        Assert.Null(list.ParentPriceListId);
        Assert.Null(list.PriceAdjustmentPercent);
    }

    [Fact]
    public void SetParent_Itself_Throws()
    {
        var list = new PriceList("N", "EUR");

        var exception = Assert.Throws<BusinessRuleViolationException>(() => list.SetParent(list.Id, null));

        Assert.Equal(PriceList.SelfParentCode, exception.Code);
    }

    [Theory]
    [InlineData(-100.01)]
    [InlineData(1000.01)]
    public void SetParent_AdjustmentOutOfRange_Throws(double adjustment)
    {
        var list = new PriceList("N", "EUR");

        Assert.Throws<ArgumentOutOfRangeException>(() => list.SetParent(Guid.NewGuid(), Math.Round((decimal)adjustment, 8, MidpointRounding.ToEven)));
    }

    [Fact]
    public void SetCode_TrimsAndClears()
    {
        var list = new PriceList("N", "EUR");

        list.SetCode(" WS ");
        Assert.Equal("WS", list.Code);

        list.SetCode(" ");
        Assert.Null(list.Code);
        Assert.Throws<ArgumentOutOfRangeException>(() => list.SetCode(new string('c', PriceList.CodeMaxLength + 1)));
    }

    [Theory]
    [InlineData("B2B", "B2B")]
    [InlineData(null, "DEFAULT")]
    public void SetChannel_AcceptsSupportedOrRestoresTheDefault(string? channel, string expected)
    {
        var list = new PriceList("N", "EUR");

        list.SetChannel(channel);

        Assert.Equal(expected, list.Channel);
    }

    [Fact]
    public void SetChannel_Unknown_Throws()
    {
        var list = new PriceList("N", "EUR");

        Assert.Throws<ArgumentOutOfRangeException>(() => list.SetChannel("MARKET"));
    }

    [Theory]
    [InlineData("SWISS_005", "SWISS_005")]
    [InlineData(null, "NONE")]
    public void SetRoundingMode_AcceptsSupportedOrRestoresNone(string? mode, string expected)
    {
        var list = new PriceList("N", "EUR");

        list.SetRoundingMode(mode);

        Assert.Equal(expected, list.RoundingMode);
    }

    [Fact]
    public void SetRoundingMode_Unknown_Throws()
    {
        var list = new PriceList("N", "EUR");

        Assert.Throws<ArgumentOutOfRangeException>(() => list.SetRoundingMode("BANKERS"));
    }

    [Theory]
    [InlineData(-1000, -1000)]
    [InlineData(1000, 1000)]
    [InlineData(7, 7)]
    [InlineData(null, 0)]
    public void SetPriority_AcceptsTheRangeAndRestoresZero(int? priority, int expected)
    {
        var list = new PriceList("N", "EUR");

        list.SetPriority(priority);

        Assert.Equal(expected, list.Priority);
    }

    [Theory]
    [InlineData(-1001)]
    [InlineData(1001)]
    public void SetPriority_OutOfRange_Throws(int priority)
    {
        var list = new PriceList("N", "EUR");

        Assert.Throws<ArgumentOutOfRangeException>(() => list.SetPriority(priority));
    }

    [Fact]
    public void AppliesOn_ActiveListWithoutWindow_IsTrue() =>
        Assert.True(new PriceList("N", "EUR").AppliesOn(Day));

    [Fact]
    public void AppliesOn_InactiveList_IsFalse()
    {
        var list = new PriceList("N", "EUR");
        list.SetActive(false);

        Assert.False(list.AppliesOn(Day));
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(5, true)]
    [InlineData(10, true)]
    [InlineData(11, false)]
    public void AppliesOn_ChecksTheValidityWindow(int offset, bool expected)
    {
        var list = new PriceList("N", "EUR");
        list.SetValidity(Day, Day.AddDays(10));

        Assert.Equal(expected, list.AppliesOn(Day.AddDays(offset)));
    }

    [Fact]
    public void AppliesOn_OpenEndedWindows_OnlyCheckTheDefinedSide()
    {
        var fromOnly = new PriceList("N", "EUR");
        fromOnly.SetValidity(Day, null);
        var toOnly = new PriceList("N", "EUR");
        toOnly.SetValidity(null, Day);

        Assert.True(fromOnly.AppliesOn(Day.AddDays(500)));
        Assert.False(fromOnly.AppliesOn(Day.AddDays(-1)));
        Assert.True(toOnly.AppliesOn(Day.AddDays(-500)));
        Assert.False(toOnly.AppliesOn(Day.AddDays(1)));
    }
}

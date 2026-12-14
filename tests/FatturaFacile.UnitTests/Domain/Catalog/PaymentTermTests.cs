// <copyright file="PaymentTermTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class PaymentTermTests
{
    [Fact]
    public void Constructor_TrimsAndAppliesDefaults()
    {
        var term = new PaymentTerm(" 30DF ", " Thirty days ");

        Assert.Equal("30DF", term.Code);
        Assert.Equal("Thirty days", term.Name);
        Assert.Equal(PaymentTerm.DefaultDays, term.Days);
        Assert.False(term.EndOfMonth);
        Assert.Null(term.DiscountPercent);
        Assert.Null(term.DiscountDays);
        Assert.Null(term.SdiTermsCode);
        Assert.Null(term.TenantId);
    }

    [Fact]
    public void Constructor_BlankCode_Throws() =>
        Assert.Throws<ArgumentException>(() => new PaymentTerm(" ", "Name"));

    [Fact]
    public void Constructor_TooLongName_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PaymentTerm("C", new string('n', PaymentTerm.NameMaxLength + 1)));

    [Fact]
    public void AssignTenant_SetsAndClearsTheTenant()
    {
        var term = new PaymentTerm("C", "N");
        var tenant = Guid.NewGuid();

        term.AssignTenant(tenant);
        Assert.Equal(tenant, term.TenantId);

        term.AssignTenant(null);
        Assert.Null(term.TenantId);
    }

    [Fact]
    public void Recode_And_Rename_NormalizeTheValues()
    {
        var term = new PaymentTerm("C", "N");

        term.Recode(" NEW ");
        term.Rename(" Renamed ");

        Assert.Equal("NEW", term.Code);
        Assert.Equal("Renamed", term.Name);
        Assert.Throws<ArgumentException>(() => term.Recode(string.Empty));
        Assert.Throws<ArgumentException>(() => term.Rename(string.Empty));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(60, 60)]
    [InlineData(365, 365)]
    [InlineData(null, PaymentTerm.DefaultDays)]
    public void ChangeDays_AcceptsTheRangeAndRestoresTheDefault(int? days, int expected)
    {
        var term = new PaymentTerm("C", "N");

        term.ChangeDays(days);

        Assert.Equal(expected, term.Days);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(366)]
    public void ChangeDays_OutOfRange_Throws(int days)
    {
        var term = new PaymentTerm("C", "N");

        Assert.Throws<ArgumentOutOfRangeException>(() => term.ChangeDays(days));
    }

    [Fact]
    public void SetEndOfMonth_TogglesTheFlag()
    {
        var term = new PaymentTerm("C", "N");

        term.SetEndOfMonth(true);
        Assert.True(term.EndOfMonth);

        term.SetEndOfMonth(false);
        Assert.False(term.EndOfMonth);
    }

    [Fact]
    public void SetDiscount_StoresTheBothValues()
    {
        var term = new PaymentTerm("C", "N");

        term.SetDiscount(2.5m, 10);

        Assert.Equal(2.5m, term.DiscountPercent);
        Assert.Equal(10, term.DiscountDays);
    }

    [Fact]
    public void SetDiscount_AcceptsTheBoundaries()
    {
        var term = new PaymentTerm("C", "N");

        term.SetDiscount(100m, 0);

        Assert.Equal(100m, term.DiscountPercent);
        Assert.Equal(0, term.DiscountDays);
    }

    [Fact]
    public void SetDiscount_BothNull_ClearsTheDiscount()
    {
        var term = new PaymentTerm("C", "N");
        term.SetDiscount(5m, 5);

        term.SetDiscount(null, null);

        Assert.Null(term.DiscountPercent);
        Assert.Null(term.DiscountDays);
    }

    [Theory]
    [InlineData(null, 5)]
    [InlineData(5.0, null)]
    [InlineData(0.0, 5)]
    [InlineData(-1.0, 5)]
    [InlineData(100.01, 5)]
    [InlineData(5.0, -1)]
    public void SetDiscount_InvalidCombination_ThrowsBusinessRule(double? percent, int? days)
    {
        var term = new PaymentTerm("C", "N");

        var exception = Assert.Throws<BusinessRuleViolationException>(() => term.SetDiscount((decimal?)percent, days));

        Assert.Equal(PaymentTerm.InvalidDiscountCode, exception.Code);
    }

    [Theory]
    [InlineData("TP01")]
    [InlineData("TP02")]
    [InlineData(null)]
    public void SetSdiTermsCode_AcceptsSupportedOrNull(string? code)
    {
        var term = new PaymentTerm("C", "N");

        term.SetSdiTermsCode(code);

        Assert.Equal(code, term.SdiTermsCode);
    }

    [Fact]
    public void SetSdiTermsCode_Unknown_Throws()
    {
        var term = new PaymentTerm("C", "N");

        Assert.Throws<ArgumentOutOfRangeException>(() => term.SetSdiTermsCode("XX"));
    }
}

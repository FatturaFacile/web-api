// <copyright file="FiscalIdentityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.UnitTests.Domain.Sales.BoundedContext;

public sealed class FiscalIdentityTests
{
    [Fact]
    public void NormalizeUid_FormatsNineDigitsAfterChe()
    {
        Assert.Equal("CHE-123.456.789", FiscalIdentity.NormalizeUid("che 123456789"));
        Assert.Equal("ABC", FiscalIdentity.NormalizeUid(" abc "));
        Assert.Throws<ArgumentNullException>(() => FiscalIdentity.NormalizeUid(null!));
    }

    [Theory]
    [InlineData("garbage")]
    [InlineData("CHE-12.34")]
    public void InvalidSwissUid_IsRejected(string uid) => Assert.False(FiscalIdentity.IsValidSwissUid(uid));

    [Theory]
    [InlineData("XX")]
    [InlineData("")]
    public void InvalidItalianFiscalCode_IsRejected(string code) => Assert.False(FiscalIdentity.IsValidItalianFiscalCode(code));

    [Fact]
    public void InvalidQrIban_IsRejected() => Assert.False(FiscalIdentity.IsValidSwissQrIban("CH00"));

    [Fact]
    public void QrReference_HasTwentySevenDigits()
    {
        var reference = FiscalIdentity.BuildSwissQrReference("1234");

        Assert.Equal(27, reference.Length);
        Assert.All(reference, c => Assert.True(char.IsAsciiDigit(c)));
    }

    [Fact]
    public void Create_WithoutAnyIdentifier_KeepsOnlyTheCountry()
    {
        var identity = FiscalIdentity.Create("ch", null, " ", null, null, null, null);

        Assert.Equal("CH", identity.Country);
        Assert.Null(identity.UidNumber);
        Assert.Null(identity.VatNumber);
    }

    [Theory]
    [InlineData("garbage", null, null, null, null)]
    [InlineData(null, null, "XX", null, null)]
    [InlineData(null, null, null, "SHORT", null)]
    [InlineData(null, null, null, null, "not-an-email")]
    public void Create_WithABadIdentifier_ThrowsABusinessRuleViolation(string? uid, string? vat, string? code, string? sdi, string? pec)
    {
        var failure = Assert.Throws<BusinessRuleViolationException>(() => FiscalIdentity.Create("CH", uid, vat, code, sdi, pec, null));

        Assert.Equal(FiscalIdentity.InvalidCode, failure.Code);
    }
}

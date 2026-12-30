// <copyright file="LedgerVatCodeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class LedgerVatCodeTests
{
    [Fact]
    public void Constructor_NormalizesTheCountryAndRoundsTheRate()
    {
        var code = new LedgerVatCode("IT-22", "Standard", "it", 22.005m);

        Assert.Equal(("IT-22", "Standard", "IT", 22.01m, 22.01m, true), (code.Code, code.Description, code.CountryIso, code.Rate, code.TaxRatePercent, code.IsActive));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    public void Constructor_RefusesARateOutsideZeroToOneHundred(double rate) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new LedgerVatCode("X", null, "IT", Math.Round((decimal)rate, 8, MidpointRounding.ToEven)));

    [Fact]
    public void Constructor_RefusesAnEmptyCode() =>
        Assert.Throws<ArgumentException>(() => new LedgerVatCode(" ", null, "IT", 1m));

    [Fact]
    public void SetTreatment_KeepsTheTreatment()
    {
        var code = new LedgerVatCode("IT-RC", null, "IT", 22m);

        code.SetTreatment("N6.9", isSplitPayment: true, isReverseCharge: true, 4.5m, "302");

        Assert.Equal(("N6.9", true, true, 4.5m, "302"), (code.Nature, code.IsSplitPayment, code.IsReverseCharge, code.SssRatePercent, code.EstvBox));
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var code = new LedgerVatCode("IT-22", null, "IT", 22m);
        var tenant = Guid.NewGuid();

        code.AssignTenant(tenant);

        Assert.Equal(tenant, code.TenantId);
    }
}

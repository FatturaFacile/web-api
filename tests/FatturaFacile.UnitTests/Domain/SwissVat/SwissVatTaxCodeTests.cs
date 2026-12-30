// <copyright file="SwissVatTaxCodeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.UnitTests.Domain.SwissVat;

public sealed class SwissVatTaxCodeTests
{
    private static readonly DateOnly Start = new(2024, 1, 1);

    private static readonly SwissVatTaxCodeValues Standard = new("Standard", null, "standard", "none", 8.1m, "303", false, true, null, Start, null, true);

    [Fact]
    public void Constructor_KeepsTheTrimmedCodeAndStartsEmpty()
    {
        var code = new SwissVatTaxCode(" S81 ");

        Assert.Equal(("S81", string.Empty, "standard", "none", "303", true, true), (code.Code, code.Name, code.RateType, code.ExemptionType, code.AfcBox, code.IsInputTaxDeductible, code.IsActive));
        Assert.Null(code.TenantId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void Constructor_RejectsABlankCode(string? value) =>
        Assert.Throws<ArgumentException>(() => new SwissVatTaxCode(value!));

    [Fact]
    public void Constructor_RejectsATooLongCode() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SwissVatTaxCode(new string('c', 41)));

    [Fact]
    public void Revise_StoresTheSettingsAndRoundsTheRate()
    {
        var code = new SwissVatTaxCode("S81");
        var values = Standard with { Description = " d ", RatePercent = 8.105m, IsBezugsteuer = true, IsInputTaxDeductible = false, SssSectorCode = "x", EffectiveTo = new DateOnly(2025, 12, 31), IsActive = false };

        code.Revise(values);

        Assert.Equal(("Standard", "d", 8.11m, true, false, "x", new DateOnly(2025, 12, 31), false), (code.Name, code.Description, code.RatePercent, code.IsBezugsteuer, code.IsInputTaxDeductible, code.SssSectorCode, code.EffectiveTo, code.IsActive));
        Assert.Equal(Start, code.EffectiveFrom);
        Assert.Equal("Standard", code.ToValues().Name);
    }

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var tenant = Guid.NewGuid();
        var code = new SwissVatTaxCode("S81");

        code.AssignTenant(tenant);

        Assert.Equal(tenant, code.TenantId);
    }

    [Theory]
    [InlineData("rateType")]
    [InlineData("exemption")]
    public void Revise_RejectsUnknownTypes(string which)
    {
        var values = string.Equals(which, "rateType", StringComparison.Ordinal) ? Standard with { RateType = "x" } : Standard with { ExemptionType = "x" };

        _ = Assert.Throws<ArgumentException>(() => new SwissVatTaxCode("S81").Revise(values));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    public void Revise_RejectsARateOutsideZeroToOneHundred(double rate) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SwissVatTaxCode("S81").Revise(Standard with { RatePercent = Math.Round((decimal)rate, 8, MidpointRounding.ToEven) }));

    [Fact]
    public void Revise_RejectsACodeThatEndsBeforeItStarts() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SwissVatTaxCode("S81").Revise(Standard with { EffectiveTo = Start.AddDays(-1) }));

    [Fact]
    public void Revise_AcceptsAnEndOnTheStartDayAndTheBoundaryRates()
    {
        var code = new SwissVatTaxCode("S81");

        code.Revise(Standard with { EffectiveTo = Start, RatePercent = 100m });
        code.Revise(Standard with { RatePercent = 0m });

        Assert.Equal(0m, code.RatePercent);
    }

    [Fact]
    public void Revise_RejectsABlankNameAndABlankBox()
    {
        _ = Assert.Throws<ArgumentException>(() => new SwissVatTaxCode("S81").Revise(Standard with { Name = " " }));
        _ = Assert.Throws<ArgumentException>(() => new SwissVatTaxCode("S81").Revise(Standard with { AfcBox = " " }));
    }

    [Fact]
    public void Revise_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => new SwissVatTaxCode("S81").Revise(null!));
}

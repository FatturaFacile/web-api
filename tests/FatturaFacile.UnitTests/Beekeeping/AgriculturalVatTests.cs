// <copyright file="AgriculturalVatTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Beekeeping;
using FatturaFacile.Domain.Beekeeping;

namespace FatturaFacile.UnitTests.Beekeeping;

/// <summary>
/// Unit tests of the agricultural VAT rules.
/// </summary>
public sealed class AgriculturalVatTests
{
    /// <summary>The Italian regimes pick their rate, deductibility and note.</summary>
    /// <param name="regime">The regime.</param>
    /// <param name="kind">The product kind.</param>
    /// <param name="rate">The expected rate.</param>
    /// <param name="deductible">Whether input VAT is deductible.</param>
    /// <param name="note">The expected note.</param>
    [Theory]
    [InlineData("special_agricultural", "honey", 8.8, false, "it_special_agricultural")]
    [InlineData("special_agricultural", "non_food", 22, true, "it_ordinary_rate")]
    [InlineData("ordinary", "honey", 10, true, "it_ordinary_rate")]
    [InlineData("ordinary", "beeswax", 22, true, "it_ordinary_rate")]
    [InlineData("exemption", "honey", 0, false, "it_exempt_art34_c6")]
    public void Quote_Italy(string regime, string kind, double rate, bool deductible, string note)
    {
        var quote = AgriculturalVat.Quote(Profile("IT", regime), kind, 100m, "direct");

        Assert.Equal(Math.Round((decimal)rate, 8, MidpointRounding.ToEven), quote.Rate);
        Assert.Equal(Math.Round((decimal)rate, 8, MidpointRounding.ToEven), quote.Vat);
        Assert.Equal(100m + Math.Round((decimal)rate, 8, MidpointRounding.ToEven), quote.Gross);
        Assert.Equal(deductible, quote.InputVatDeductible);
        Assert.Equal([note], quote.Notes);
    }

    /// <summary>The tenant overrides win and the exemption warns above its threshold.</summary>
    [Fact]
    public void Quote_OverridesAndThreshold()
    {
        var overridden = Profile("IT", "special_agricultural") with
        {
            CompensationOverrides = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["beeswax"] = 7.3m },
        };
        Assert.Equal(14.6m, AgriculturalVat.Quote(overridden, "beeswax", 200m, "direct").Vat);

        var exempt = Profile("IT", "exemption") with { AnnualTurnover = 6500m };
        Assert.Equal(["it_exempt_art34_c6"], AgriculturalVat.Quote(exempt, "honey", 500m, "direct").Notes);
        Assert.Contains("it_exemption_threshold_exceeded", AgriculturalVat.Quote(exempt, "honey", 600m, "direct").Notes);
    }

    /// <summary>Switzerland charges the reduced rate on food and the standard rate on the rest.</summary>
    /// <param name="kind">The product kind.</param>
    /// <param name="rate">The expected rate.</param>
    [Theory]
    [InlineData("honey", 2.6)]
    [InlineData("propolis", 2.6)]
    [InlineData("beeswax", 8.1)]
    [InlineData("non_food", 8.1)]
    public void Quote_Switzerland(string kind, double rate) =>
        Assert.Equal(Math.Round((decimal)rate, 8, MidpointRounding.ToEven), AgriculturalVat.Quote(Profile("CH", "standard"), kind, 100m, "wholesale").Rate);

    /// <summary>Each country has its own regimes.</summary>
    [Fact]
    public void Regimes_DependOnCountry()
    {
        Assert.Equal("standard", AgriculturalVat.DefaultRegime("CH"));
        Assert.Equal("special_agricultural", AgriculturalVat.DefaultRegime("IT"));
        Assert.True(AgriculturalVat.IsAllowedRegime("IT", "exemption"));
        Assert.False(AgriculturalVat.IsAllowedRegime("IT", "standard"));
        Assert.False(AgriculturalVat.IsAllowedRegime("CH", "exemption"));
    }

    private static TaxProfileDto Profile(string country, string regime) =>
        new(country, regime, new Dictionary<string, decimal>(StringComparer.Ordinal), 0m, BeekeepingParameters.ItalianCompensationRates);
}

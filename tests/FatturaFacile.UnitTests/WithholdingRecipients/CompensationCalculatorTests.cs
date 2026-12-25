// <copyright file="CompensationCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.WithholdingRecipients;
using FatturaFacile.Application.WithholdingRecipients.Calculation;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.UnitTests.WithholdingRecipients;

/// <summary>Tests the calculators against the figures of the legacy application.</summary>
public sealed class CompensationCalculatorTests
{
    private static readonly DateOnly Paid = new(2026, 6, 15);

    /// <summary>A young author deducts 40 percent and is withheld on the rest.</summary>
    [Fact]
    public void Royalty_DeductsTheFlatRate()
    {
        var result = Calculate(RecipientRegimes.AuthorRoyalty, 1000m, i => i with { BirthDate = new DateOnly(2000, 1, 1) });

        Assert.Equal(400m, result.FlatRateDeduction);
        Assert.Equal(600m, result.TaxableBase);
        Assert.Equal(120m, result.Withholding);
        Assert.Equal(880m, result.NetPayable);
        Assert.Equal("B", result.CuCausal);
    }

    /// <summary>A small occasional fee carries the revenue stamp.</summary>
    [Fact]
    public void Occasional_AppliesTheStamp()
    {
        var result = Calculate(RecipientRegimes.OccasionalWorker, 800m);

        Assert.Equal(2m, result.StampDuty);
        Assert.Equal(160m, result.Withholding);
        Assert.Equal(638m, result.NetPayable);
    }

    /// <summary>INPS is due only on the part of the year above 5,000, one third to the worker.</summary>
    [Fact]
    public void Occasional_ChargesInpsAboveTheThreshold()
    {
        var result = Calculate(RecipientRegimes.OccasionalWorker, 2500m, i => i with { PriorCompanyIncome = 3000m, ThirdPartyIncome = 1000m });

        Assert.Equal(1500m, result.InpsBase);
        Assert.Equal(505.80m, result.InpsTotal);
        Assert.Equal(168.60m, result.InpsWorker);
        Assert.Equal(337.20m, result.InpsCompany);
        Assert.Equal(1829.40m, result.NetPayable);
        Assert.Equal(2837.20m, result.CompanyCost);
    }

    /// <summary>Amateur sports work is tiered on the income of the year.</summary>
    [Fact]
    public void Sports_AreTiered()
    {
        var second = Calculate(RecipientRegimes.AmateurSports, 5000m, i => i with { PriorCompanyIncome = 4000m });
        var third = Calculate(RecipientRegimes.AmateurSports, 8000m, i => i with { PriorCompanyIncome = 9000m });

        Assert.Equal(2000m, second.InpsBase);
        Assert.Equal(0m, second.Withholding);
        Assert.Equal(2000m, third.TaxableBase);
        Assert.Equal(460m, third.Withholding);
        Assert.Equal(6000m, third.NonTaxable);
        Assert.Equal("24", third.NonTaxableCode);
    }

    /// <summary>Agent commissions feed Enasarco up to the ceiling and FIRR.</summary>
    [Fact]
    public void Agent_AppliesEnasarcoCeiling()
    {
        var first = Calculate(RecipientRegimes.Agent25Bis, 40000m, i => i with { EnasarcoMandate = EnasarcoMandates.Mono, FirrEnabled = true });
        var second = Calculate(RecipientRegimes.Agent25Bis, 10000m, i => i with { EnasarcoMandate = EnasarcoMandates.Mono, PriorCompanyIncome = 40000m });

        Assert.Equal(40000m, first.EnasarcoBase);
        Assert.Equal(3500m, first.EnasarcoAgent);
        Assert.Equal(4600m, first.Withholding);
        Assert.Equal(770m, first.FirrAccrual);
        Assert.Equal("Q", first.CuCausal);
        Assert.Equal(6000m, second.EnasarcoBase);
        Assert.Equal(525m, second.EnasarcoAgent);
        Assert.Equal(0m, second.FirrAccrual);
    }

    /// <summary>The declaration of an agent reduces the taxable base to 20 percent.</summary>
    [Fact]
    public void Agent_WithDeclaration_ReducesTheBase()
    {
        var result = Calculate(
            RecipientRegimes.Agent25Bis,
            10000m,
            i => i with { EnasarcoMandate = EnasarcoMandates.Pluri, HasReducedWithholdingCertificate = true });

        Assert.Equal(2000m, result.TaxableBase);
        Assert.Equal(460m, result.Withholding);
        Assert.Equal("R", result.CuCausal);
    }

    /// <summary>Swiss minor wages are exempt until the yearly limit is passed, then due on the whole wage.</summary>
    [Fact]
    public void SwissDeMinimis_CatchesUpOnceTheLimitIsPassed()
    {
        var exempt = Calculate(RecipientRegimes.SwissDeMinimis, 1000m);
        var passed = Calculate(RecipientRegimes.SwissDeMinimis, 2000m, i => i with { PriorCompanyIncome = 1000m });

        Assert.Equal(0m, exempt.AvsBase);
        Assert.Equal("CHF", exempt.Currency);
        Assert.Equal(3000m, passed.AvsBase);
    }

    /// <summary>The F24 lines exist only for Italian regimes.</summary>
    [Fact]
    public void F24Lines_AreItalianOnly()
    {
        var italian = Calculate(RecipientRegimes.AuthorRoyalty, 1000m);
        var swiss = Calculate(RecipientRegimes.SwissForeignArtist, 1000m);

        var lines = RecipientF24Lines.Build(RecipientRegimes.AuthorRoyalty, italian, Paid, 2026);

        var line = Assert.Single(lines);
        Assert.Equal("1040", line.TaxCode);
        Assert.Equal("06", line.ReferenceMonth);
        Assert.Empty(RecipientF24Lines.Build(RecipientRegimes.SwissForeignArtist, swiss, Paid, 2026));
    }

    /// <summary>The birth date is read from a personal Codice Fiscale only.</summary>
    /// <param name="code">The code.</param>
    /// <param name="expected">The expected date, or <see langword="null"/>.</param>
    [Theory]
    [InlineData("RSSMRA85T10A562S", "1985-12-10")]
    [InlineData("BNCLRA05A41H501X", "2005-01-01")]
    [InlineData("12345678901", null)]
    public void FiscalCode_GivesTheBirthDate(string code, string? expected) =>
        Assert.Equal(expected, ItalianFiscalCode.BirthDate(code, Paid)?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));

    /// <summary>The progress of a recipient counts the income certified from other clients of the same year.</summary>
    [Fact]
    public void Thresholds_FollowTheRegime()
    {
        var profile = new RecipientProfile { Regime = RecipientRegimes.AmateurSports, ThirdPartyIncomeYear = 2026, ThirdPartyYtdIncome = 1000m };

        var sports = RecipientThresholds.Of(profile, 2026, 500m);
        var otherYear = RecipientThresholds.Of(profile, 2025, 500m);
        profile.Regime = RecipientRegimes.AuthorRoyalty;

        Assert.Equal(["sports_5000", "sports_15000"], sports.Select(t => t.Key));
        Assert.Equal(1500m, sports[0].Current);
        Assert.Equal(500m, otherYear[0].Current);
        Assert.Empty(RecipientThresholds.Of(profile, 2026, 500m));
    }

    private static CompensationResult Calculate(string regime, decimal gross, Func<CompensationInput, CompensationInput>? change = null)
    {
        var input = new CompensationInput { Regime = regime, Gross = gross, PaymentDate = Paid, TaxYear = 2026 };
        return CompensationCalculators.Calculate(change?.Invoke(input) ?? input);
    }
}

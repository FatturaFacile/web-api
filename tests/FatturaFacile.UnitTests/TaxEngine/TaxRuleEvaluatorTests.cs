// <copyright file="TaxRuleEvaluatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TaxEngine;
using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.UnitTests.TaxEngine;

/// <summary>Tests of the decision matrix and the national strategies.</summary>
public sealed class TaxRuleEvaluatorTests
{
    private static readonly TaxThresholdsDto Below = new(false, false, 9000m, 0m, false, false, 10_000m, 100_000m);

    /// <summary>The first rule whose criteria hold wins and every rule looked at is traced.</summary>
    [Fact]
    public void Evaluate_ReturnsFirstMatchWithTrace()
    {
        var iossOnly = new TaxEngineRule { Key = "ioss", Priority = 10, ShipToCountry = "EU", MaxConsignmentValueEur = 150m };
        var fallback = new TaxEngineRule { Key = "any", Priority = 20 };

        var match = TaxRuleEvaluator.Evaluate(Input(), [iossOnly, fallback], Below, "en");

        Assert.NotNull(match);
        Assert.Equal("any", match.Rule.Key);
        Assert.Equal(2, match.Trace.Count);
        Assert.False(match.Trace[0].Matched);
    }

    /// <summary>A matrix without a matching rule gives nothing.</summary>
    [Fact]
    public void Evaluate_NoRule_ReturnsNull() =>
        Assert.Null(TaxRuleEvaluator.Evaluate(Input(), [new TaxEngineRule { Key = "ch", SellerCountry = "CH" }], Below, "en"));

    /// <summary>The Italian strategy warns near the threshold and the Swiss one owns the mail-order regime.</summary>
    [Fact]
    public void Strategies_AddTheirWarnings()
    {
        var proRata = new ProRataDto(false, [], TaxAllocationMethods.DayCount, 1, 0, 0, 0, 0, []);
        var italian = new TaxTreatment(Input(), TaxRegimes.None, proRata, Below, []);
        var mailOrder = italian with { Regime = TaxRegimes.ChMailOrder };

        Assert.False(new SwissTaxStrategy().Supports(italian));
        Assert.True(new SwissTaxStrategy().Supports(mailOrder));
        Assert.Contains("oss_threshold_near", new ItalianTaxStrategy().Refine(italian).Warnings);
        Assert.Contains("mail_order", new SwissTaxStrategy().Refine(mailOrder).Flags);
    }

    private static TaxDeterminationInput Input() => new()
    {
        SellerCountry = "IT",
        ShipFromCountry = "IT",
        ShipToCountry = "DE",
        BuyerType = TaxBuyerTypes.Consumer,
        ProductGroup = TaxProductGroups.StandardGoods,
        NetAmount = 100m,
        Currency = "EUR",
        InvoiceDate = new DateOnly(2026, 1, 1),
    };
}

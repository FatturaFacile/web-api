// <copyright file="FiscalRetailRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.UnitTests.Application.FiscalRetail;

/// <summary>The pricing, payment codes and validators of fiscal retail.</summary>
public sealed class FiscalRetailRulesTests
{
    /// <summary>Amounts are rounded to the cent away from zero.</summary>
    [Fact]
    public void Price_RoundsAwayFromZero()
    {
        var line = CommercialDocumentLineDraft.Price("Coffee", 0.5m, 0.25m, 22m, null);

        Assert.Equal((0.13m, 0.03m), (line.NetAmount, line.TaxAmount));
    }

    /// <summary>A till line keeps the amounts the customer paid, discount included.</summary>
    [Fact]
    public void From_KeepsTheAmountsOfTheSale()
    {
        var line = CommercialDocumentLineDraft.From(new PosOrderLine { Description = "Coffee", Quantity = 3m, UnitPriceNet = 10m, VatRate = 22m, NetAmount = 27m, VatAmount = 5.94m });

        Assert.Equal((27m, 5.94m, 9m), (line.NetAmount, line.TaxAmount, line.UnitPrice));
    }

    /// <summary>The tender that paid most gives the code.</summary>
    /// <param name="tender">The tender.</param>
    /// <param name="expected">The code.</param>
    [Theory]
    [InlineData(PosTenderTypes.Cash, "MP01")]
    [InlineData(PosTenderTypes.Twint, "MP08")]
    [InlineData(PosTenderTypes.GiftCard, "MP05")]
    public void PaymentCode_FollowsTheMainTender(string tender, string expected) =>
        Assert.Equal(expected, PosPaymentCodes.Of([(tender, 10m), ("other", 1m)]));

    /// <summary>Lines are required without a till sale and repeated return lines are refused.</summary>
    [Fact]
    public void Validators_RefuseIncompleteRequests()
    {
        var line = Guid.NewGuid();

        Assert.False(new IssueCommercialDocumentCommandValidator().Validate(new IssueCommercialDocumentCommand(null, null, null)).IsValid);
        Assert.True(new IssueCommercialDocumentCommandValidator().Validate(new IssueCommercialDocumentCommand(Guid.NewGuid(), null, null)).IsValid);
        Assert.False(new ReturnCommercialDocumentCommandValidator().Validate(new ReturnCommercialDocumentCommand([new(line, 1m), new(line, 1m)])).IsValid);
        Assert.False(new CloseCorrispettiviDayCommandValidator().Validate(new CloseCorrispettiviDayCommand("1.1.2026")).IsValid);
        Assert.False(new GetCorrispettiviRegisterQueryValidator().Validate(new GetCorrispettiviRegisterQuery(2026, 13)).IsValid);
    }
}

// <copyright file="FxIntercompanyWithholdingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Accounting;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The withholding tax on the interest of an intercompany financing under the Italian and the Swiss rules.</summary>
public sealed class FxIntercompanyWithholdingTests
{
    private static readonly FxItalyAccountingStrategy Italy = new();
    private static readonly FxSwitzerlandAccountingStrategy Switzerland = new();

    [Fact]
    public void Italy_TaxesOnlyTheInterestPaidToANonResidentThatIsNotAssociated()
    {
        var resident = Italy.WithholdingOnIntercompanyInterest(1_000m, "it", associatedCompany: false);
        var associated = Italy.WithholdingOnIntercompanyInterest(1_000m, "CH", associatedCompany: true);
        var other = Italy.WithholdingOnIntercompanyInterest(1_000.555m, "CH", associatedCompany: false);

        Assert.Equal((0m, 0m, "it_interest_resident_no_withholding"), (resident.Rate, resident.Amount, resident.Code));
        Assert.Equal((0m, 0m, "it_interest_associated_directive"), (associated.Rate, associated.Amount, associated.Code));
        Assert.Equal((26m, 260.14m, "it_interest_non_resident_26"), (other.Rate, other.Amount, other.Code));
        _ = Assert.Throws<ArgumentNullException>(() => Italy.WithholdingOnIntercompanyInterest(1m, null!, associatedCompany: true));
    }

    [Fact]
    public void Switzerland_DoesNotTaxArmsLengthInterest()
    {
        var associated = Switzerland.WithholdingOnIntercompanyInterest(1_000m, "IT", associatedCompany: true);
        var other = Switzerland.WithholdingOnIntercompanyInterest(1_000m, "FR", associatedCompany: false);

        Assert.Equal((0m, 0m, "ch_interest_intercompany_no_vt"), (associated.Rate, associated.Amount, associated.Code));
        Assert.Equal(associated, other);
    }
}

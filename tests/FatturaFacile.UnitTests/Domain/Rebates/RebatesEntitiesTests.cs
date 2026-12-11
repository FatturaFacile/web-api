// <copyright file="RebatesEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Rebates;

namespace FatturaFacile.UnitTests.Domain.Rebates;

public sealed class RebatesEntitiesTests
{
    private static readonly Guid Contact = Guid.CreateVersion7();

    public static RebateAgreementTerms Terms() =>
        new()
        {
            ContactId = Contact,
            StartsOn = new DateOnly(2027, 1, 1),
            EndsOn = new DateOnly(2027, 12, 31),
        };

    [Fact]
    public void TheCatalogues_ListEveryAcceptedValue()
    {
        Assert.Equal(["sales", "purchase"], RebateDirections.All);
        Assert.Equal(["retroactive", "incremental"], RebateTierModes.All);
        Assert.Equal(["tiered_volume", "fixed_bonus", "marketing_contribution"], RebateTypes.All);
        Assert.Equal(["monthly", "quarterly", "custom"], RebateAccrualFrequencies.All);
        Assert.Equal(["draft", "active", "closed", "cancelled"], RebateAgreementStatuses.All);
        Assert.Equal(["marketing", "co_marketing", "listing"], RebateContributionKinds.All);
        Assert.Equal(["planned", "accrued", "settled", "cancelled"], RebateContributionStatuses.All);
    }

    [Fact]
    public void TheTerms_DefaultToASalesRetroactiveTieredMonthlyProgramme()
    {
        var terms = new RebateAgreementTerms();

        Assert.Equal((RebateDirections.Sales, RebateTierModes.Retroactive, RebateTypes.TieredVolume, RebateAccrualFrequencies.Monthly, "EUR"), (terms.Direction, terms.TierMode, terms.RebateType, terms.AccrualFrequency, terms.Currency));
    }

    [Fact]
    public void AnAgreement_StartsAsATrimmedDraftOfVersionOne_WithRoundedAmounts()
    {
        var agreement = new RebateAgreement("  VOL-1 ", " Volume ", Terms() with { Currency = "chf", Notes = " note ", FixedBonusTarget = 10.005m, FixedBonusAmount = 2.004m, RebateType = RebateTypes.FixedBonus });

        Assert.Equal(("VOL-1", "Volume", "CHF", "note", RebateAgreementStatuses.Draft, 1), (agreement.Code, agreement.Name, agreement.Currency, agreement.Notes, agreement.Status, agreement.Version));
        Assert.Equal((10.01m, 2.00m, true, false), (agreement.FixedBonusTarget, agreement.FixedBonusAmount, agreement.IsDraft, agreement.IsPurchase));
        Assert.Null(agreement.TenantId);
        Assert.Null(agreement.CompanyId);
    }

    [Fact]
    public void AnAgreement_RefusesBlankTextsAndUnknownValues()
    {
        Assert.Throws<ArgumentException>(() => new RebateAgreement(" ", "Name", Terms()));
        Assert.Throws<ArgumentException>(() => new RebateAgreement("C", " ", Terms()));
        Assert.Throws<ArgumentNullException>(() => new RebateAgreement("C", "N", null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RebateAgreement("C", "N", Terms() with { Direction = "sideways" }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RebateAgreement("C", "N", Terms() with { TierMode = "x" }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RebateAgreement("C", "N", Terms() with { RebateType = "x" }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RebateAgreement("C", "N", Terms() with { AccrualFrequency = "x" }));
        Assert.Throws<ArgumentException>(() => new RebateAgreement("C", "N", Terms() with { Currency = " " }));
    }

    [Fact]
    public void AnAgreement_IsRedefinedRenamedAnnotatedAndRetargeted()
    {
        var agreement = new RebateAgreement("C", "N", Terms());
        var account = Guid.CreateVersion7();
        var other = Guid.CreateVersion7();
        var contract = Guid.CreateVersion7();

        agreement.Redefine(Terms() with { Direction = RebateDirections.Purchase, TierMode = RebateTierModes.Incremental, SupplierContractId = contract, AccrualFrequency = RebateAccrualFrequencies.Custom, AccrualAccountId = account, IncomeAccountId = other, ContactId = other });
        agreement.Rename(" Renamed ");
        agreement.Recode(" C2 ");
        agreement.Annotate(" text ");
        agreement.SetEndsOn(new DateOnly(2028, 6, 30));
        agreement.SetAccounts(other, account);
        agreement.SetAccrualFrequency(RebateAccrualFrequencies.Quarterly);
        agreement.BumpVersion();

        Assert.Equal(("Renamed", "C2", "text", new DateOnly(2028, 6, 30), RebateAccrualFrequencies.Quarterly, 2), (agreement.Name, agreement.Code, agreement.Notes, agreement.EndsOn, agreement.AccrualFrequency, agreement.Version));
        Assert.Equal((RebateDirections.Purchase, RebateTierModes.Incremental, contract, other, account, other, true), (agreement.Direction, agreement.TierMode, agreement.SupplierContractId, agreement.AccrualAccountId, agreement.IncomeAccountId, agreement.ContactId, agreement.IsPurchase));
        agreement.Annotate(null);
        Assert.Null(agreement.Notes);
        Assert.Throws<ArgumentOutOfRangeException>(() => agreement.SetAccrualFrequency("hourly"));
        Assert.Throws<ArgumentNullException>(() => agreement.Redefine(null!));
        Assert.Throws<ArgumentException>(() => agreement.Rename(" "));
        Assert.Throws<ArgumentException>(() => agreement.Recode(" "));
    }

    [Fact]
    public void AnAgreement_GoesFromDraftToActiveToClosed()
    {
        var agreement = new RebateAgreement("C", "N", Terms());

        agreement.Activate();
        var active = (agreement.Status, agreement.IsDraft);
        agreement.Close();

        Assert.Equal((RebateAgreementStatuses.Active, false), active);
        Assert.Equal(RebateAgreementStatuses.Closed, agreement.Status);
    }

    [Fact]
    public void AnAgreementTier_RoundsItsAmountsAndRates()
    {
        var agreement = Guid.CreateVersion7();

        var tier = new RebateTier(agreement, 1000.005m, 2.12345m, 5.555m);
        var plain = new RebateTier(agreement, 0m, 1m, flatAmount: null);

        Assert.Equal((agreement, 1000.01m, 2.1235m, 5.56m), (tier.AgreementId, tier.ThresholdAmount, tier.RatePercent, tier.FlatAmount));
        Assert.Null(plain.FlatAmount);
        tier.AssignTenant(Contact);
        tier.AssignCompany(Contact);
        Assert.Equal((Contact, Contact), (tier.TenantId, tier.CompanyId));
    }

    [Fact]
    public void AContribution_IsPlannedAndChangesItsFields()
    {
        var agreement = Guid.CreateVersion7();
        var contribution = new RebateContribution(agreement, RebateContributionKinds.Listing, " Fee ", 10.555m, new DateOnly(2027, 3, 1));

        contribution.Change(RebateContributionKinds.Marketing, "Flyer", 20m, new DateOnly(2027, 4, 1));
        contribution.AssignTenant(Contact);
        contribution.AssignCompany(Contact);

        Assert.Equal((agreement, RebateContributionKinds.Marketing, "Flyer", 20m, new DateOnly(2027, 4, 1), RebateContributionStatuses.Planned, true), (contribution.AgreementId, contribution.Kind, contribution.Description, contribution.Amount, contribution.DueOn, contribution.Status, contribution.IsPlanned));
        Assert.Null(contribution.AccrualId);
        Assert.Equal((Contact, Contact), (contribution.TenantId, contribution.CompanyId));
        Assert.Equal(10.56m, new RebateContribution(agreement, RebateContributionKinds.CoMarketing, "X", 10.555m, new DateOnly(2027, 3, 1)).Amount);
    }

    [Fact]
    public void AContribution_RefusesAnUnknownKindAndABlankDescription()
    {
        var agreement = Guid.CreateVersion7();

        Assert.Throws<ArgumentOutOfRangeException>(() => new RebateContribution(agreement, "gift", "X", 1m, new DateOnly(2027, 1, 1)));
        Assert.Throws<ArgumentException>(() => new RebateContribution(agreement, RebateContributionKinds.Listing, " ", 1m, new DateOnly(2027, 1, 1)));
    }
}

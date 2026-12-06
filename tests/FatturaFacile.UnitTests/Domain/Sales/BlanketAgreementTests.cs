// <copyright file="BlanketAgreementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class BlanketAgreementTests
{
    private static readonly DateOnly From = new(2026, 1, 1);
    private static readonly DateOnly To = new(2026, 12, 31);
    private static readonly DateTime Moment = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void New_StartsAsADraftWithTheDefaultTerms()
    {
        var contact = Guid.NewGuid();

        var agreement = new BlanketAgreement(contact, " BA-2026-0001 ", BlanketAgreementTypes.ValueBased, From, To);

        Assert.Equal((contact, "BA-2026-0001", "value_based", From, To), (agreement.ContactId, agreement.AgreementNumber, agreement.AgreementType, agreement.ValidFrom, agreement.ValidTo));
        Assert.Equal(("draft", "EUR", 1m, "fixed_contract_price", 0m), (agreement.Status, agreement.CurrencyCode, agreement.ExchangeRate, agreement.PricingLockMode, agreement.OverReleaseTolerancePercent));
        Assert.Equal((0m, 0m, 0m), (agreement.TotalCommittedAmount, agreement.TotalCalledOffAmount, agreement.RemainingAmount));
        Assert.Null(agreement.PaymentTerms);
        Assert.Null(agreement.Incoterms);
        Assert.Null(agreement.Notes);
        Assert.Null(agreement.RenewedFromId);
        Assert.Null(agreement.ActivatedAt);
        Assert.Null(agreement.ClosedAt);
        Assert.Null(agreement.TenantId);
    }

    [Fact]
    public void New_AcceptsAOneDayPeriod() =>
        Assert.Equal(From, new BlanketAgreement(Guid.NewGuid(), "BA-1", BlanketAgreementTypes.QuantityBased, From, From).ValidTo);

    [Fact]
    public void New_RefusesABlankOrTooLongNumber()
    {
        Assert.Throws<ArgumentException>(() => new BlanketAgreement(Guid.NewGuid(), " ", BlanketAgreementTypes.QuantityBased, From, To));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BlanketAgreement(Guid.NewGuid(), new string('n', BlanketAgreement.NumberMaxLength + 1), BlanketAgreementTypes.QuantityBased, From, To));
    }

    [Fact]
    public void New_RefusesAnUnknownOrMissingType()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BlanketAgreement(Guid.NewGuid(), "BA-1", "bogus", From, To));
        Assert.Throws<ArgumentNullException>(() => new BlanketAgreement(Guid.NewGuid(), "BA-1", null!, From, To));
    }

    [Fact]
    public void New_RefusesAReversedPeriod() =>
        Assert.Throws<ArgumentException>(() => new BlanketAgreement(Guid.NewGuid(), "BA-1", BlanketAgreementTypes.QuantityBased, To, From));

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var tenant = Guid.NewGuid();
        var agreement = Create();

        agreement.AssignTenant(tenant);

        Assert.Equal(tenant, agreement.TenantId);
    }

    [Fact]
    public void SetTerms_NormalizesTheCurrencyAndTheTexts()
    {
        var agreement = Create();

        agreement.SetTerms(" chf ", 1.5m, BlanketPricingLockModes.SpotPriceWithDiscount, 12.5m, " 60 days ", " DAP ", " note ");

        Assert.Equal(("CHF", 1.5m, "spot_price_with_discount", 12.5m), (agreement.CurrencyCode, agreement.ExchangeRate, agreement.PricingLockMode, agreement.OverReleaseTolerancePercent));
        Assert.Equal(("60 days", "DAP", "note"), (agreement.PaymentTerms, agreement.Incoterms, agreement.Notes));
    }

    [Fact]
    public void SetTerms_ClearsTheBlankTexts()
    {
        var agreement = Create();
        agreement.SetTerms("EUR", 1m, BlanketPricingLockModes.FixedContractPrice, 0m, "60 days", "DAP", "note");

        agreement.SetTerms("EUR", 1m, BlanketPricingLockModes.FixedContractPrice, 0m, " ", null, string.Empty);

        Assert.Null(agreement.PaymentTerms);
        Assert.Null(agreement.Incoterms);
        Assert.Null(agreement.Notes);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void SetTerms_AcceptsTheToleranceBounds(int tolerance)
    {
        var agreement = Create();

        agreement.SetTerms("EUR", 1m, BlanketPricingLockModes.FixedContractPrice, tolerance, null, null, null);

        Assert.Equal(tolerance, agreement.OverReleaseTolerancePercent);
    }

    [Fact]
    public void SetTerms_RefusesAnInvalidCurrency()
    {
        var agreement = Create();

        Assert.Throws<ArgumentException>(() => agreement.SetTerms(" ", 1m, BlanketPricingLockModes.FixedContractPrice, 0m, null, null, null));
        Assert.Throws<ArgumentNullException>(() => agreement.SetTerms(null!, 1m, BlanketPricingLockModes.FixedContractPrice, 0m, null, null, null));
        Assert.Throws<ArgumentException>(() => agreement.SetTerms("EU", 1m, BlanketPricingLockModes.FixedContractPrice, 0m, null, null, null));
        Assert.Throws<ArgumentException>(() => agreement.SetTerms("EURO", 1m, BlanketPricingLockModes.FixedContractPrice, 0m, null, null, null));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void SetTerms_RefusesANonPositiveExchangeRate(int rate) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create().SetTerms("EUR", rate, BlanketPricingLockModes.FixedContractPrice, 0m, null, null, null));

    [Fact]
    public void SetTerms_RefusesAnUnknownPricingLockMode() =>
        Assert.Throws<ArgumentException>(() => Create().SetTerms("EUR", 1m, "bogus", 0m, null, null, null));

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void SetTerms_RefusesAToleranceOutOfRange(int tolerance) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create().SetTerms("EUR", 1m, BlanketPricingLockModes.FixedContractPrice, tolerance, null, null, null));

    [Fact]
    public void SetTerms_RefusesTooLongTexts()
    {
        var agreement = Create();

        Assert.Throws<ArgumentOutOfRangeException>(() => agreement.SetTerms("EUR", 1m, BlanketPricingLockModes.FixedContractPrice, 0m, new string('p', BlanketAgreement.PaymentTermsMaxLength + 1), null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => agreement.SetTerms("EUR", 1m, BlanketPricingLockModes.FixedContractPrice, 0m, null, new string('i', BlanketAgreement.IncotermsMaxLength + 1), null));
    }

    [Fact]
    public void ChangeValidity_MovesThePeriod()
    {
        var agreement = Create();

        agreement.ChangeValidity(new DateOnly(2027, 1, 1), new DateOnly(2027, 6, 30));

        Assert.Equal((new DateOnly(2027, 1, 1), new DateOnly(2027, 6, 30)), (agreement.ValidFrom, agreement.ValidTo));
    }

    [Fact]
    public void ChangeValidity_RefusesAReversedPeriodAndKeepsTheOldOne()
    {
        var agreement = Create();

        Assert.Throws<ArgumentException>(() => agreement.ChangeValidity(To, From));

        Assert.Equal((From, To), (agreement.ValidFrom, agreement.ValidTo));
    }

    [Fact]
    public void LinkRenewal_KeepsTheSource()
    {
        var source = Guid.NewGuid();
        var agreement = Create();

        agreement.LinkRenewal(source);

        Assert.Equal(source, agreement.RenewedFromId);
    }

    [Fact]
    public void SetCommitted_TruncatesTheAmount()
    {
        var agreement = Create();

        agreement.SetCommitted(123.456789m);

        Assert.Equal(123.4567m, agreement.TotalCommittedAmount);
    }

    [Fact]
    public void SetCommitted_RefusesANegativeAmount() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create().SetCommitted(-1m));

    [Fact]
    public void MoveTo_Active_StampsTheActivation()
    {
        var agreement = Create();

        agreement.MoveTo(BlanketAgreementStatuses.Active, Moment);

        Assert.Equal(("active", Moment, null), (agreement.Status, agreement.ActivatedAt, agreement.ClosedAt));
    }

    [Fact]
    public void MoveTo_Closed_StampsTheClosure()
    {
        var agreement = Create();
        agreement.MoveTo(BlanketAgreementStatuses.Active, Moment);

        agreement.MoveTo(BlanketAgreementStatuses.Closed, Moment.AddDays(1));

        Assert.Equal(("closed", Moment, Moment.AddDays(1)), (agreement.Status, agreement.ActivatedAt, agreement.ClosedAt));
    }

    [Fact]
    public void MoveTo_Suspended_StampsNothing()
    {
        var agreement = Create();
        agreement.MoveTo(BlanketAgreementStatuses.Active, Moment);

        agreement.MoveTo(BlanketAgreementStatuses.Suspended, Moment.AddDays(1));

        Assert.Equal(("suspended", Moment, null), (agreement.Status, agreement.ActivatedAt, agreement.ClosedAt));
    }

    [Fact]
    public void MoveTo_AnInvalidTransition_Throws()
    {
        var agreement = Create();

        _ = Assert.Throws<InvalidOperationException>(() => agreement.MoveTo(BlanketAgreementStatuses.Suspended, Moment));
        Assert.Equal("draft", agreement.Status);
    }

    [Fact]
    public void CanMoveTo_FollowsTheStatusMachine()
    {
        var agreement = Create();

        Assert.True(agreement.CanMoveTo(BlanketAgreementStatuses.Active));
        Assert.True(agreement.CanMoveTo(BlanketAgreementStatuses.Closed));
        Assert.False(agreement.CanMoveTo(BlanketAgreementStatuses.Suspended));
    }

    [Fact]
    public void AddCalledOff_AccumulatesAndExposesTheRemainingAmount()
    {
        var agreement = Create();
        agreement.SetCommitted(1000m);

        agreement.AddCalledOff(250.123456m);
        agreement.AddCalledOff(100m);

        Assert.Equal((350.1234m, 649.8766m), (agreement.TotalCalledOffAmount, agreement.RemainingAmount));
    }

    [Fact]
    public void AddCalledOff_RefusesANegativeAmount() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create().AddCalledOff(-1m));

    [Fact]
    public void RestoreCalledOff_GivesTheAmountBackAndNeverGoesBelowZero()
    {
        var agreement = Create();
        agreement.AddCalledOff(300m);

        agreement.RestoreCalledOff(100m);
        Assert.Equal(200m, agreement.TotalCalledOffAmount);

        agreement.RestoreCalledOff(500m);
        Assert.Equal(0m, agreement.TotalCalledOffAmount);
    }

    [Fact]
    public void RestoreCalledOff_RefusesANegativeAmount() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create().RestoreCalledOff(-1m));

    [Fact]
    public void MarkExhausted_OnlyAffectsAnActiveAgreement()
    {
        var draft = Create();
        var active = Create();
        active.MoveTo(BlanketAgreementStatuses.Active, Moment);

        draft.MarkExhausted();
        active.MarkExhausted();

        Assert.Equal("draft", draft.Status);
        Assert.Equal("exhausted", active.Status);
    }

    [Fact]
    public void ResumeFromExhausted_OnlyAffectsAnExhaustedAgreement()
    {
        var active = Create();
        active.MoveTo(BlanketAgreementStatuses.Active, Moment);
        var exhausted = Create();
        exhausted.MoveTo(BlanketAgreementStatuses.Active, Moment);
        exhausted.MarkExhausted();

        active.ResumeFromExhausted();
        exhausted.ResumeFromExhausted();

        Assert.Equal("active", active.Status);
        Assert.Equal("active", exhausted.Status);
    }

    [Fact]
    public void ResumeFromExhausted_LeavesADraftUntouched()
    {
        var draft = Create();

        draft.ResumeFromExhausted();

        Assert.Equal("draft", draft.Status);
    }

    [Theory]
    [InlineData("active", true)]
    [InlineData("suspended", true)]
    [InlineData("draft", false)]
    [InlineData("exhausted", false)]
    [InlineData("expired", false)]
    [InlineData("closed", false)]
    public void Expire_OnlyAppliesToActiveOrSuspendedAgreements(string status, bool expected)
    {
        var agreement = InStatus(status);

        var expired = agreement.Expire();

        Assert.Equal(expected, expired);
        Assert.Equal(expected ? "expired" : status, agreement.Status);
    }

    private static BlanketAgreement Create() => new(Guid.NewGuid(), "BA-2026-0001", BlanketAgreementTypes.QuantityBased, From, To);

    private static BlanketAgreement InStatus(string status)
    {
        var agreement = Create();
        switch (status)
        {
            case "draft":
                break;
            case "closed":
                agreement.MoveTo(BlanketAgreementStatuses.Closed, Moment);
                break;
            default:
                agreement.MoveTo(BlanketAgreementStatuses.Active, Moment);
                if (string.Equals(status, "suspended", StringComparison.Ordinal))
                {
                    agreement.MoveTo(BlanketAgreementStatuses.Suspended, Moment);
                }
                else if (string.Equals(status, "exhausted", StringComparison.Ordinal))
                {
                    agreement.MarkExhausted();
                }
                else if (string.Equals(status, "expired", StringComparison.Ordinal))
                {
                    _ = agreement.Expire();
                }

                break;
        }

        return agreement;
    }
}

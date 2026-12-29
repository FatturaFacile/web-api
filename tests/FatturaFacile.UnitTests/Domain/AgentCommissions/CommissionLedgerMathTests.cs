// <copyright file="CommissionLedgerMathTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.UnitTests.Domain.AgentCommissions;

public sealed class CommissionLedgerMathTests
{
    private static readonly DateOnly Day = new(2026, 3, 10);

    [Theory]
    [InlineData("2.345", "2.35")]
    [InlineData("-2.345", "-2.35")]
    [InlineData("2.344", "2.34")]
    [InlineData("0", "0")]
    public void Round_GoesAwayFromZeroOnTheMidpoint(string value, string expected) =>
        Assert.Equal(
            decimal.Parse(expected, CultureInfo.InvariantCulture),
            CommissionMath.Round(decimal.Parse(value, CultureInfo.InvariantCulture)));

    [Fact]
    public void Round_AcceptsAnotherScale() => Assert.Equal(1.2346m, CommissionMath.Round(1.23456m, CommissionMath.RateScale));

    [Fact]
    public void PercentOf_RoundsToCents()
    {
        Assert.Equal(55.00m, CommissionMath.PercentOf(1000m, 5.5m));
        Assert.Equal(18.33m, CommissionMath.PercentOf(333.33m, 5.5m));
        Assert.Equal(1.26m, CommissionMath.PercentOf(50.55m, 2.5m));
        Assert.Equal(0m, CommissionMath.PercentOf(0m, 5m));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 0)]
    [InlineData(0.4, 0.4)]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    public void Fraction_IsClampedBetweenZeroAndOne(double value, double expected) =>
        Assert.Equal(Math.Round((decimal)expected, 8, MidpointRounding.ToEven), CommissionMath.Fraction(Math.Round((decimal)value, 8, MidpointRounding.ToEven)));

    [Fact]
    public void Spread_SharesTheAmountByBase_AndTheLastLineTakesTheRemainder()
    {
        Assert.Equal([1.67m, 3.33m, 5.00m], FixedCommissionSpreader.Spread(10m, [100m, 200m, 300m]));
        Assert.Equal([5.00m], FixedCommissionSpreader.Spread(5m, [200m]));
        Assert.Empty(FixedCommissionSpreader.Spread(10m, []));
    }

    [Fact]
    public void Spread_WithABaseThatAddsUpToZero_GivesTheWholeAmountToTheLastLine()
    {
        Assert.Equal([0m, 10m], FixedCommissionSpreader.Spread(10m, [100m, -100m]));
        Assert.Equal([0m, 0m, 10m], FixedCommissionSpreader.Spread(10m, [0m, 0m, 0m]));
    }

    [Fact]
    public void Spread_RejectsMissingBases() => Assert.Throws<ArgumentNullException>(() => FixedCommissionSpreader.Spread(1m, null!));

    [Fact]
    public void ParentSplit_ShareOfCommission_TakesAPercentageOfTheCommission()
    {
        var split = ParentSplit.Of(SplitModes.ShareOfCommission, 20m, 100m, 1000m);

        Assert.Equal(80m, split.Primary);
        Assert.Equal(20m, split.Override);
    }

    [Theory]
    [InlineData(SplitModes.AdditionalRate)]
    [InlineData(null)]
    [InlineData("unknown")]
    public void ParentSplit_AnyOtherMode_AddsAPercentageOfTheBase(string? mode)
    {
        var split = ParentSplit.Of(mode, 2.5m, 80m, 1000m);

        Assert.Equal(80m, split.Primary);
        Assert.Equal(25m, split.Override);
        Assert.Equal(1.26m, ParentSplit.Of(mode, 2.5m, 4.04m, 50.55m).Override);
    }

    [Fact]
    public void InvoiceRatios_AreTheCreditedCollectedAndReconciledShares()
    {
        Assert.Equal(new InvoiceRatios(0m, 0.4m, 0.4m), InvoiceRatios.Of(1000m, 0m, 400m, 400m));
        Assert.Equal(new InvoiceRatios(0.5m, 0.5m, 0.2m), InvoiceRatios.Of(1000m, 500m, 250m, 100m));
    }

    [Fact]
    public void InvoiceRatios_AreClamped_AndZeroWhenNothingIsDue()
    {
        Assert.Equal(new InvoiceRatios(0m, 1m, 1m), InvoiceRatios.Of(100m, 0m, 300m, 300m));
        Assert.Equal(new InvoiceRatios(1m, 0m, 0m), InvoiceRatios.Of(1000m, 1000m, 0m, 0m));
        Assert.Equal(new InvoiceRatios(1m, 0m, 0m), InvoiceRatios.Of(1000m, 1500m, 0m, 0m));
        Assert.Equal(new InvoiceRatios(0m, 0m, 0m), InvoiceRatios.Of(0m, 0m, 0m, 0m));
    }

    [Fact]
    public void Evaluate_OnTheInvoicedBasis_ReducesTheCommissionByTheCredit()
    {
        var entry = Entry(AccrualBases.Invoiced, 1000m, 55m);

        var result = EntryEligibility.Evaluate(entry, new InvoiceRatios(0.5m, 0m, 0m));

        Assert.Equal(27.5m, result.Credited);
        Assert.Equal(27.5m, result.Effective);
        Assert.Equal(27.5m, result.Target);
        Assert.Equal(27.5m, result.Delta);
        Assert.Equal(EntryStatuses.Eligible, result.Status);
    }

    [Fact]
    public void Evaluate_OnTheCollectedBasis_ReleasesTheReconciledShare()
    {
        var entry = Entry(AccrualBases.Collected, 1000m, 100m);

        var partial = EntryEligibility.Evaluate(entry, new InvoiceRatios(0m, 0.4m, 0.4m));
        var awaiting = EntryEligibility.Evaluate(entry, new InvoiceRatios(0m, 0.4m, 0m));
        var pending = EntryEligibility.Evaluate(entry, new InvoiceRatios(0m, 0m, 0m));
        var full = EntryEligibility.Evaluate(entry, new InvoiceRatios(0m, 1m, 1m));

        Assert.Equal(40m, partial.Target);
        Assert.Equal(EntryStatuses.PartiallyEligible, partial.Status);
        Assert.Equal(0m, awaiting.Target);
        Assert.Equal(EntryStatuses.AwaitingReconciliation, awaiting.Status);
        Assert.Equal(EntryStatuses.PendingCollection, pending.Status);
        Assert.Equal(100m, full.Target);
        Assert.Equal(EntryStatuses.Eligible, full.Status);
    }

    [Fact]
    public void Evaluate_TheDeltaIsTheChangeFromTheAmountAlreadyEligible()
    {
        var entry = Entry(AccrualBases.Collected, 1000m, 100m);
        entry.ApplyEligibility(0m, 40m, 0.4m, 0.4m, EntryStatuses.PartiallyEligible);

        var more = EntryEligibility.Evaluate(entry, new InvoiceRatios(0m, 1m, 0.6m));
        var less = EntryEligibility.Evaluate(entry, new InvoiceRatios(0m, 1m, 0.1m));

        Assert.Equal(20m, more.Delta);
        Assert.Equal(-30m, less.Delta);
    }

    [Fact]
    public void Evaluate_ACommissionFullyCredited_IsCancelled()
    {
        var entry = Entry(AccrualBases.Invoiced, 1000m, 100m);

        var result = EntryEligibility.Evaluate(entry, new InvoiceRatios(1m, 0m, 0m));

        Assert.Equal(100m, result.Credited);
        Assert.Equal(0m, result.Effective);
        Assert.Equal(EntryStatuses.Cancelled, result.Status);
    }

    [Fact]
    public void Evaluate_ACommissionPaidInFull_IsSettled()
    {
        var entry = Entry(AccrualBases.Invoiced, 1000m, 55m);
        entry.ApplyEligibility(0m, 55m, 0m, 0m, EntryStatuses.Eligible);
        entry.RecordSettled(55m);

        var result = EntryEligibility.Evaluate(entry, new InvoiceRatios(0m, 0m, 0m));

        Assert.Equal(EntryStatuses.Settled, result.Status);
        Assert.Equal(0m, result.Delta);
    }

    [Fact]
    public void Evaluate_AZeroCommission_IsEligibleNotSettled()
    {
        var entry = Entry(AccrualBases.Invoiced, 0m, 0m);

        Assert.Equal(EntryStatuses.Eligible, EntryEligibility.Evaluate(entry, new InvoiceRatios(0m, 0m, 0m)).Status);
    }

    [Fact]
    public void Evaluate_AndStatusOf_RejectAMissingEntry()
    {
        Assert.Throws<ArgumentNullException>(() => EntryEligibility.Evaluate(null!, default));
        Assert.Throws<ArgumentNullException>(() => EntryEligibility.StatusOf(null!, 0m, 0m, default));
    }

    [Theory]
    [InlineData(false, 5, false, MovementKinds.Accrual)]
    [InlineData(false, -5, false, MovementKinds.CreditNote)]
    [InlineData(true, 5, false, MovementKinds.Release)]
    [InlineData(true, -5, false, MovementKinds.Reversal)]
    [InlineData(true, 5, true, MovementKinds.CreditNote)]
    [InlineData(false, 5, true, MovementKinds.CreditNote)]
    public void MovementKindOf_NamesTheChange(bool collected, int delta, bool voided, string expected) =>
        Assert.Equal(expected, EntryEligibility.MovementKindOf(collected, delta, voided));

    [Fact]
    public void TheMandate_IsTheOneTheTypeImplies_ElseTheOneOfTheProfile_ElseMulti()
    {
        var representative = Guid.CreateVersion7();

        Assert.Equal(EnasarcoMandates.SingleMandate, AgentFiscalRules.MandateOf(new AgentProfile(representative, AgentTypes.SingleMandate, FiscalRegimes.Enasarco) { EnasarcoMandate = EnasarcoMandates.Multi }));
        Assert.Equal(EnasarcoMandates.Multi, AgentFiscalRules.MandateOf(new AgentProfile(representative, AgentTypes.MultiMandate, FiscalRegimes.Enasarco) { EnasarcoMandate = EnasarcoMandates.SingleMandate }));
        Assert.Equal(EnasarcoMandates.SingleMandate, AgentFiscalRules.MandateOf(new AgentProfile(representative, AgentTypes.Direct, FiscalRegimes.Enasarco) { EnasarcoMandate = EnasarcoMandates.SingleMandate }));
        Assert.Equal(EnasarcoMandates.Multi, AgentFiscalRules.MandateOf(new AgentProfile(representative, AgentTypes.Direct, FiscalRegimes.Enasarco)));
        Assert.Throws<ArgumentNullException>(() => AgentFiscalRules.MandateOf(null!));
    }

    [Theory]
    [InlineData(FiscalRegimes.Enasarco, true)]
    [InlineData(FiscalRegimes.Aec, true)]
    [InlineData(FiscalRegimes.SwissDirect, false)]
    [InlineData(FiscalRegimes.None, false)]
    public void TheItalianRegimes_AreEnasarcoAndAec(string regime, bool expected)
    {
        Assert.Equal(expected, AgentFiscalRules.IsItalianRegime(new AgentProfile(Guid.CreateVersion7(), AgentTypes.Direct, regime)));
        Assert.Throws<ArgumentNullException>(() => AgentFiscalRules.IsItalianRegime(null!));
    }

    [Fact]
    public void AnEntry_StartsEligibleOnTheInvoicedBasisAndPendingOnTheCollectedBasis()
    {
        Assert.Equal(EntryStatuses.Eligible, Entry(AccrualBases.Invoiced, 100m, 5m).Status);
        Assert.Equal(EntryStatuses.PendingCollection, Entry(AccrualBases.Collected, 100m, 5m).Status);
        Assert.Equal(5m, Entry(AccrualBases.Invoiced, 100m, 5m).EffectiveAmount);
    }

    [Fact]
    public void AnEntry_AppliesTheEligibilityAndRecordsWhatIsSettled()
    {
        var entry = Entry(AccrualBases.Collected, 1000m, 100m);

        entry.ApplyEligibility(10m, 40m, 0.5m, 0.4m, EntryStatuses.PartiallyEligible);
        entry.RecordSettled(15m);
        entry.AssignTenant(Guid.CreateVersion7());

        Assert.Equal(90m, entry.EffectiveAmount);
        Assert.Equal(40m, entry.EligibleAmount);
        Assert.Equal(0.5m, entry.CollectedRatio);
        Assert.Equal(0.4m, entry.ReconciledRatio);
        Assert.Equal(15m, entry.SettledAmount);
        Assert.Equal(EntryStatuses.PartiallyEligible, entry.Status);
        Assert.NotNull(entry.TenantId);
        Assert.Throws<ArgumentException>(() => entry.ApplyEligibility(0m, 0m, 0m, 0m, " "));
    }

    [Fact]
    public void TheEntitiesOfTheLedger_RefuseBlankText()
    {
        var id = Guid.CreateVersion7();

        Assert.Throws<ArgumentException>(() => new CommissionEntry(id, " ", id, id, AccrualBases.Invoiced, "CHF", Day));
        Assert.Throws<ArgumentException>(() => new CommissionEntry(id, EntryRoles.Primary, id, id, string.Empty, "CHF", Day));
        Assert.Throws<ArgumentException>(() => new CommissionEntry(id, EntryRoles.Primary, id, id, AccrualBases.Invoiced, " ", Day));
        Assert.Throws<ArgumentException>(() => new EntryMovement(id, " ", 1m, Day, null));
        Assert.Throws<ArgumentException>(() => new FiscalParameter(" ", null, null));
        Assert.Throws<ArgumentException>(() => new Statement(id, " ", PeriodTypes.Monthly, Day, Day, "CHF"));
        Assert.Throws<ArgumentException>(() => new Statement(id, "S-1", " ", Day, Day, "CHF"));
        Assert.Throws<ArgumentException>(() => new Statement(id, "S-1", PeriodTypes.Monthly, Day, Day, " "));
    }

    [Fact]
    public void TheMovementsStatementsAndBalancesKeepTheirValues()
    {
        var id = Guid.CreateVersion7();
        var movement = new EntryMovement(id, MovementKinds.Release, 12.5m, Day, "note");
        var statement = new Statement(id, "S-1", PeriodTypes.Quarterly, Day, Day.AddDays(30), "CHF");
        var balance = new AgentYearBalance(id, 2026) { CommissionYtd = 5m };
        var parameter = new FiscalParameter(FiscalParameterCodes.VatRate, null, 2026);
        movement.AssignTenant(id);
        statement.AssignTenant(id);
        balance.AssignTenant(id);

        Assert.Equal((id, MovementKinds.Release, 12.5m, Day, "note", id), (movement.EntryId, movement.Kind, movement.Amount, movement.OccurredOn, movement.Note, movement.TenantId));
        Assert.Equal((id, "S-1", PeriodTypes.Quarterly, "CHF", StatementStatuses.Draft, id), (statement.AgentProfileId, statement.Number, statement.PeriodType, statement.Currency, statement.Status, statement.TenantId));
        Assert.Equal((id, 2026, 5m, id), (balance.AgentProfileId, balance.Year, balance.CommissionYtd, balance.TenantId));
        Assert.False(parameter.IsOverride);
        parameter.AssignTenant(id);
        Assert.True(parameter.IsOverride);
    }

    private static CommissionEntry Entry(string basis, decimal baseAmount, decimal commission)
    {
        var id = Guid.CreateVersion7();
        var entry = new CommissionEntry(id, EntryRoles.Primary, id, id, basis, "CHF", Day);
        entry.SetAmounts(baseAmount, commission);
        return entry;
    }
}

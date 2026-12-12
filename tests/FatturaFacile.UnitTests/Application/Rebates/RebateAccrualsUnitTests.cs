// <copyright file="RebateAccrualsUnitTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates;
using FatturaFacile.Application.Rebates.Accruals;
using FatturaFacile.Application.Rebates.Agreements;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Rebates.Runs;
using FatturaFacile.Application.Rebates.Settlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Rebates;

public sealed class RebateAccrualsUnitTests
{
    private static readonly Guid Id = Guid.CreateVersion7();

    private static readonly RebateTierStep[] Scale =
    [
        new(0m, 1m, null),
        new(10000m, 2m, 50m),
        new(50000m, 3m, null),
    ];

    [Fact]
    public void Retroactive_AppliesTheRateOfTheHighestTierToTheWholeVolume_WithItsFlatAmount()
    {
        var earning = RebateTierCalculator.RebateOn(Scale, 15000m, RebateTierModes.Retroactive);

        Assert.Equal((350m, 2m), (earning.Rebate, earning.RatePercent));
    }

    [Fact]
    public void Incremental_EarnsTheRateOfEveryBand_AndEveryFlatAmountReached()
    {
        var earning = RebateTierCalculator.RebateOn(Scale, 15000m, RebateTierModes.Incremental);

        Assert.Equal((250m, 2m), (earning.Rebate, earning.RatePercent));
    }

    [Fact]
    public void TheScale_IsSortedBeforeItIsRead()
    {
        RebateTierStep[] shuffled = [Scale[2], Scale[0], Scale[1]];

        Assert.Equal(350m, RebateTierCalculator.RebateOn(shuffled, 15000m, RebateTierModes.Retroactive).Rebate);
    }

    [Fact]
    public void NoVolume_OrAVolumeBelowTheFirstTier_EarnsNothing()
    {
        RebateTierStep[] high = [new(1000m, 5m, null)];

        Assert.Equal(new RebateEarning(0m, RatePercent: null), RebateTierCalculator.RebateOn(Scale, 0m, RebateTierModes.Retroactive));
        Assert.Equal(new RebateEarning(0m, RatePercent: null), RebateTierCalculator.RebateOn(Scale, -5m, RebateTierModes.Incremental));
        Assert.Equal(new RebateEarning(0m, RatePercent: null), RebateTierCalculator.RebateOn(high, 500m, RebateTierModes.Retroactive));
    }

    [Fact]
    public void TheFixedBonus_IsEarnedWhole_OnceTheTargetIsReached()
    {
        Assert.Equal(200.01m, RebateTierCalculator.FixedBonusOn(1000m, 200.005m, 1000m));
        Assert.Equal(0m, RebateTierCalculator.FixedBonusOn(1000m, 200m, 999.99m));
        Assert.Equal(0m, RebateTierCalculator.FixedBonusOn(0m, 200m, 0m));
    }

    [Fact]
    public void TheProgress_ShowsTheCurrentAndTheNextTier_AndWhatReachingItEarns()
    {
        var progress = RebateTierCalculator.Progress(Scale, 20000m, RebateTierModes.Retroactive);

        Assert.Equal(Scale[1], progress.CurrentTier);
        Assert.Equal(Scale[2], progress.NextTier);
        Assert.Equal((400m, 30000m, 25m, 1500m, 1100m), (progress.AccruedRebate, progress.DistanceToNext, progress.ProgressPercent, progress.ProjectedRebateAtNext, progress.ProjectedGain));
    }

    [Fact]
    public void TheProgress_AtTheTop_HasNoNextTier()
    {
        var progress = RebateTierCalculator.Progress(Scale, 60000m, RebateTierModes.Retroactive);

        Assert.Equal(Scale[2], progress.CurrentTier);
        Assert.Null(progress.NextTier);
        Assert.Equal((100m, 1800m), (progress.ProgressPercent, progress.AccruedRebate));
        Assert.Null(progress.DistanceToNext);
        Assert.Null(progress.ProjectedRebateAtNext);
        Assert.Null(progress.ProjectedGain);
    }

    [Fact]
    public void TheProgress_WithoutVolume_IsBelowEveryTier_AndNeverNegative()
    {
        var none = RebateTierCalculator.Progress(Scale, 0m, RebateTierModes.Retroactive);
        var negative = RebateTierCalculator.Progress([new RebateTierStep(100m, 1m, null)], -5m, RebateTierModes.Retroactive);

        Assert.Null(none.CurrentTier);
        Assert.Equal((0m, 0m), (none.ProgressPercent, none.AccruedRebate));
        Assert.Equal(0m, negative.ProgressPercent);
    }

    [Fact]
    public void TheCalculator_RefusesNoScale()
    {
        Assert.Throws<ArgumentNullException>(() => RebateTierCalculator.RebateOn(null!, 1m, RebateTierModes.Retroactive));
        Assert.Throws<ArgumentNullException>(() => RebateTierCalculator.Progress(null!, 1m, RebateTierModes.Retroactive));
        Assert.Throws<ArgumentNullException>(() => RebateTierStep.From(null!));
        Assert.Equal(1.01m, RebateTierCalculator.Round(1.005m));
    }

    [Fact]
    public void ATierStep_ReadsATierOfTheAgreement()
    {
        var step = RebateTierStep.From(new RebateTier(Id, 10.005m, 1.5m, 2m));

        Assert.Equal(new RebateTierStep(10.01m, 1.5m, 2m), step);
    }

    [Fact]
    public void TheRunPeriod_FollowsTheFrequencyOfTheAgreement_AndNeverStartsBeforeIt()
    {
        var end = new DateOnly(2027, 5, 17);

        Assert.Equal((new DateOnly(2027, 5, 1), end), RebateRunPeriods.For(Agreement(), end, customStart: null));
        Assert.Equal((new DateOnly(2027, 4, 1), end), RebateRunPeriods.For(Agreement(RebateAccrualFrequencies.Quarterly), end, customStart: null));
        Assert.Equal((new DateOnly(2027, 2, 10), end), RebateRunPeriods.For(Agreement(RebateAccrualFrequencies.Custom), end, new DateOnly(2027, 2, 10)));
        Assert.Equal((new DateOnly(2027, 1, 1), end), RebateRunPeriods.For(Agreement(RebateAccrualFrequencies.Custom), end, customStart: null));
        Assert.Equal((new DateOnly(2027, 1, 1), end), RebateRunPeriods.For(Agreement(RebateAccrualFrequencies.Custom), end, new DateOnly(2026, 6, 1)));
        Assert.Equal((new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 20)), RebateRunPeriods.For(Agreement(RebateAccrualFrequencies.Quarterly), new DateOnly(2027, 1, 20), customStart: null));
        Assert.Throws<ArgumentNullException>(() => RebateRunPeriods.For(null!, end, customStart: null));
    }

    [Fact]
    public void TheNewErrors_CarryTheirCodesAndFields()
    {
        Assert.Equal(RebateErrors.RunNotFoundCode, RebateErrors.RunNotFound().Code);
        Assert.IsType<EntityNotFoundException>(RebateErrors.RunNotFound());
        var rules = new (FieldRuleViolationException Error, string Code, string Field)[]
        {
            (RebateErrors.AccrualDateOutside(new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31)), RebateErrors.AccrualDateOutsideCode, "as_of"),
            (RebateErrors.NothingToSettle(), RebateErrors.NothingToSettleCode, "agreement"),
            (RebateErrors.TaxRateRequired(), RebateErrors.TaxRateRequiredCode, "tax_rate"),
            (RebateErrors.RunPurchaseOnly(), RebateErrors.RunPurchaseOnlyCode, "agreement"),
            (RebateErrors.RunPeriodLocked(new DateOnly(2027, 3, 31)), RebateErrors.RunPeriodLockedCode, "period_end"),
            (RebateErrors.RunNotPosted(), RebateErrors.RunNotPostedCode, "run"),
            (RebateErrors.RunNotLatest(), RebateErrors.RunNotLatestCode, "run"),
            (RebateErrors.RunAlreadySettled(), RebateErrors.RunAlreadySettledCode, "run"),
        };

        Assert.All(rules, rule => Assert.Equal((rule.Code, rule.Field), (rule.Error.Code, rule.Error.Field)));
        var outside = RebateErrors.AccrualDateOutside(new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31));
        Assert.Equal(("2027-01-01", "2027-12-31"), (outside.Parameters!["from"], outside.Parameters["to"]));
        Assert.Equal("2027-03-31", RebateErrors.RunPeriodLocked(new DateOnly(2027, 3, 31)).Parameters!["date"]);
    }

    [Fact]
    public void TheForms_CheckTheirFields()
    {
        var calculate = new CalculateRebateCommandValidator();
        var progress = new GetRebateProgressQueryValidator();
        var settle = new SettleRebateCommandValidator();
        var run = new CreateRebateAccrualRunCommandValidator();
        var reverse = new ReverseRebateAccrualRunCommandValidator();
        var settlements = new ListRebateSettlementsQueryValidator();

        Assert.True(calculate.Validate(new CalculateRebateCommand(Id)).IsValid);
        Assert.True(progress.Validate(new GetRebateProgressQuery(Id, null)).IsValid);
        Assert.True(progress.Validate(new GetRebateProgressQuery(Id, "2027-03-31")).IsValid);
        Assert.Equal("as_of", Assert.Single(progress.Validate(new GetRebateProgressQuery(Id, "31/03/2027")).Errors).PropertyName);
        Assert.True(settle.Validate(new SettleRebateCommand(Id)).IsValid);
        Assert.True(settle.Validate(new SettleRebateCommand(Id) { TaxRate = new Optional<decimal?>(22m), Notes = new Optional<string?>("n"), SettledOn = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)) }).IsValid);
        Assert.Equal("tax_rate", Assert.Single(settle.Validate(new SettleRebateCommand(Id) { TaxRate = new Optional<decimal?>(101m) }).Errors).PropertyName);
        Assert.Equal("notes", Assert.Single(settle.Validate(new SettleRebateCommand(Id) { Notes = new Optional<string?>(new string('x', 2001)) }).Errors).PropertyName);
        Assert.True(run.Validate(new CreateRebateAccrualRunCommand(Id)).IsValid);
        Assert.True(run.Validate(new CreateRebateAccrualRunCommand(Id) { PeriodStart = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)), PeriodEnd = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)) }).IsValid);
        Assert.Equal("period_start", Assert.Single(run.Validate(new CreateRebateAccrualRunCommand(Id) { PeriodStart = new Optional<DateOnly?>(new DateOnly(2027, 2, 1)), PeriodEnd = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)) }).Errors).PropertyName);
        Assert.Equal("reason", Assert.Single(reverse.Validate(new ReverseRebateAccrualRunCommand(Id)).Errors).PropertyName);
        Assert.True(reverse.Validate(new ReverseRebateAccrualRunCommand(Id) { Reason = new Optional<string?>("Wrong period") }).IsValid);
        Assert.Equal("reason", Assert.Single(reverse.Validate(new ReverseRebateAccrualRunCommand(Id) { Reason = new Optional<string?>(new string('x', 201)) }).Errors).PropertyName);
        Assert.True(settlements.Validate(new ListRebateSettlementsQuery(new GridRequest(page: 1, perPage: 10), null)).IsValid);
        Assert.Equal("agreement_id", Assert.Single(settlements.Validate(new ListRebateSettlementsQuery(new GridRequest(page: 1, perPage: 10), "nope")).Errors).PropertyName);
    }

    [Fact]
    public void ThePresenter_ShowsTheAccrualsTheRunsAndTheSettlements()
    {
        var accrual = new RebateAccrual(Id, new DateOnly(2027, 3, 31), 1000m, 20m, 20m, 2m, accrualRunId: null);
        var run = new RebateAccrualRun(Id, new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31));
        var line = new RebateAccrualLine(run.Id, Id, "FA-1", "TD04", new DateOnly(2027, 3, 5), -10m);
        var agreement = Agreement();
        var settlement = new RebateSettlement(agreement.Id, 20m, "EUR", RebateSettlementTypes.SupplierClaim, creditNoteId: null, new DateOnly(2027, 4, 1), notes: null);

        Assert.Equal((RebateAccrualStatuses.Accrued, 20m), (RebatePresenter.Present(accrual).Status, RebatePresenter.Present(accrual).RebateAmount));
        Assert.Equal(-10m, Assert.Single(RebatePresenter.Present(run, [line]).Lines).NetAmount);
        var shown = RebatePresenter.Present(settlement, agreement, [accrual]);
        Assert.Equal(("N", RebateSettlementStatuses.Settled, 1), (shown.Agreement!.Name, shown.Status, shown.Accruals!.Count));
        var bare = RebatePresenter.Present(settlement, agreement: null, accruals: null);
        Assert.Null(bare.Agreement);
        Assert.Null(bare.Accruals);
        Assert.Throws<ArgumentNullException>(() => RebatePresenter.Present(null!));
        Assert.Throws<ArgumentNullException>(() => RebatePresenter.Present(null!, []));
        Assert.Throws<ArgumentNullException>(() => RebatePresenter.Present(run, null!));
        Assert.Throws<ArgumentNullException>(() => RebatePresenter.Present(null!, agreement, null));
    }

    [Fact]
    public void TheRegistration_AddsTheAccrualServices()
    {
        var services = new ServiceCollection().AddRebates();

        Assert.Contains(services, d => d.ServiceType == typeof(RebateVolumeReader));
        Assert.Contains(services, d => d.ServiceType == typeof(RebateEarnings));
        Assert.Contains(services, d => d.ServiceType == typeof(RebateAccrualService));
        Assert.Contains(services, d => d.ServiceType == typeof(IRebateLedgerPoster) && d.ImplementationType == typeof(LedgerRebateLedgerPoster));
    }

    [Fact]
    public async Task ADraftThatAlreadyAccrued_CannotBeDeleted()
    {
        var agreements = new Mock<IRepository<RebateAgreement>>();
        _ = agreements.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(Agreement());
        var accruals = new Mock<IRepository<RebateAccrual>>();
        _ = accruals.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<RebateAccrual, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new DeleteRebateAgreementCommandHandler(agreements.Object, new Mock<IRepository<RebateTier>>().Object, new Mock<IRepository<RebateContribution>>().Object, accruals.Object, new Mock<IUnitOfWork>().Object);

        var refused = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new DeleteRebateAgreementCommand(Id), CancellationToken.None));

        Assert.Equal(RebateErrors.AgreementDeleteDraftOnlyCode, refused.Code);
    }

    private static RebateAgreement Agreement(string frequency = RebateAccrualFrequencies.Monthly) =>
        new("C", "N", new RebateAgreementTerms { ContactId = Id, StartsOn = new DateOnly(2027, 1, 1), EndsOn = new DateOnly(2027, 12, 31), AccrualFrequency = frequency });
}
